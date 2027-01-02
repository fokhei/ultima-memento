/***************************************************************************
 *                             ScriptCompiler.cs
 *                            -------------------
 *   begin                : May 1, 2002
 *   copyright            : (C) The RunUO Software Team
 *   email                : info@runuo.com
 *
 *   $Id$
 *
 ***************************************************************************/

/***************************************************************************
 *
 *   This program is free software; you can redistribute it and/or modify
 *   it under the terms of the GNU General Public License as published by
 *   the Free Software Foundation; either version 2 of the License, or
 *   (at your option) any later version.
 *
 ***************************************************************************/

using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.CSharp;
using Microsoft.VisualBasic;
using System.Diagnostics;

namespace Server
{
	public static class ScriptCompiler
	{
		private static Assembly[] m_Assemblies;

		public static Assembly[] Assemblies
		{
			get
			{
				return m_Assemblies;
			}
			set
			{
				m_Assemblies = value;
			}
		}

		private static List<string> m_AdditionalReferences = new List<string>();

		public static string[] GetReferenceAssemblies()
		{
			List<string> list = new List<string>();

			string path = Path.Combine( Core.BaseDirectory, "Data/System/CFG/Assemblies.cfg" );

			if( File.Exists( path ) )
			{
				using( StreamReader ip = new StreamReader( path ) )
				{
					string line;

					while( (line = ip.ReadLine()) != null )
					{
						if( line.Length > 0 && !line.StartsWith( "#" ) )
							list.Add( line );
					}
				}
			}

			list.Add( Core.ExePath );

			list.AddRange( m_AdditionalReferences );

			return list.ToArray();
		}

		public static string GetDefines()
		{
			StringBuilder sb = null;

#if MONO
			AppendDefine( ref sb, "/d:MONO" );
#endif

			//These two defines are legacy, ie, depreciated.
			if( Core.Is64Bit )
				AppendDefine( ref sb, "/d:x64" );

			AppendDefine( ref sb, "/d:Framework_2_0" );

#if Framework_4_0
			AppendDefine( ref sb, "/d:Framework_4_0" );
#endif

			return (sb == null ? null : sb.ToString());
		}

		public static void AppendDefine( ref StringBuilder sb, string define )
		{
			if( sb == null )
				sb = new StringBuilder();
			else
				sb.Append( ' ' );

			sb.Append( define );
		}

		private static byte[] GetHashCode( string compiledFile, string[] scriptFiles, bool debug )
		{
			using( MemoryStream ms = new MemoryStream() )
			{
				using( BinaryWriter bin = new BinaryWriter( ms ) )
				{
					FileInfo fileInfo = new FileInfo( compiledFile );

					bin.Write( fileInfo.LastWriteTimeUtc.Ticks );

					foreach( string scriptFile in scriptFiles )
					{
						fileInfo = new FileInfo( scriptFile );

						bin.Write( fileInfo.LastWriteTimeUtc.Ticks );
					}

					bin.Write( debug );
					bin.Write( Core.Version.ToString() );

					ms.Position = 0;

					using( SHA1 sha1 = SHA1.Create() )
					{
						return sha1.ComputeHash( ms );
					}
				}
			}
		}

		public static bool CompileCSScripts( out Assembly assembly )
		{
			return CompileCSScripts( false, true, out assembly );
		}

		public static bool CompileCSScripts( bool debug, out Assembly assembly )
		{
			return CompileCSScripts( debug, true, out assembly );
		}

		public static bool CompileCSScripts( bool debug, bool cache, out Assembly assembly )
		{
			DeleteFiles( "Data.ref" );

			string[] files = GetScripts( "*.cs" );

			if( files.Length == 0 )
			{
				Console.WriteLine( "no files found." );
				assembly = null;
				return true;
			}

			if( File.Exists( "Data/Data.bin" ) )
			{
				if( cache && File.Exists( "Data/Data.hash" ) )
				{
					try
					{
						byte[] hashCode = GetHashCode( "Data/Data.bin", files, debug );

						using( FileStream fs = new FileStream( "Data/Data.hash", FileMode.Open, FileAccess.Read, FileShare.Read ) )
						{
							using( BinaryReader bin = new BinaryReader( fs ) )
							{
								byte[] bytes = bin.ReadBytes( hashCode.Length );

								if( bytes.Length == hashCode.Length )
								{
									bool valid = true;

									for( int i = 0; i < bytes.Length; ++i )
									{
										if( bytes[i] != hashCode[i] )
										{
											valid = false;
											break;
										}
									}

									if( valid )
									{
										assembly = Assembly.LoadFrom( "Data/Data.bin" );

										if( !m_AdditionalReferences.Contains( assembly.Location ) )
										{
											m_AdditionalReferences.Add( assembly.Location );
										}

										//Console.WriteLine( "done (cached)" );

										return true;
									}
								}
							}
						}
					}
					catch
					{
					}
				}
			}

			DeleteFiles( "Data*.bin" );

			string path = GetUnusedPath( "Data" );
			string roslynCsc = Path.Combine( Core.BaseDirectory, "Roslyn", "csc.exe" );

			if( !File.Exists( roslynCsc ) )
			{
				Console.WriteLine( "ScriptCompiler: Roslyn csc.exe not found at {0}", roslynCsc );
				assembly = null;
				return false;
			}

			string rspPath = Path.Combine( Core.BaseDirectory, "Data", "Data.rsp" );
			using( StreamWriter rsp = new StreamWriter( rspPath, false, Encoding.UTF8 ) )
			{
				rsp.WriteLine( "/nologo" );
				rsp.WriteLine( "/utf8output" );
				rsp.WriteLine( "/nowarn:0162,0168,0169,0184,0219,0649" );
				rsp.WriteLine( "/target:library" );
				rsp.WriteLine( "/langversion:latest" );
				rsp.WriteLine( "/out:\"{0}\"", path );

				if( debug )
				{
					rsp.WriteLine( "/debug+" );
					rsp.WriteLine( "/optimize-" );
				}
				else
				{
					rsp.WriteLine( "/debug-" );
					rsp.WriteLine( "/optimize+" );
				}

				if( Core.HaltOnWarning )
					rsp.WriteLine( "/warn:4" );

				string defines = GetDefines();
				if( defines != null )
					rsp.WriteLine( defines );

				foreach( string refAsm in GetReferenceAssemblies() )
					rsp.WriteLine( "/r:\"{0}\"", refAsm );

				foreach( string file in files )
					rsp.WriteLine( "\"{0}\"", file );
			}

			CompilerResults results = new CompilerResults( new TempFileCollection() );
			int exitCode = RunRoslynCsc( roslynCsc, rspPath, results );

			m_AdditionalReferences.Add( path );

			Display( results );

			if( exitCode != 0 )
			{
				assembly = null;
				return false;
			}

#if !MONO
			if( results.Errors.Count > 0 )
			{
				foreach( CompilerError err in results.Errors )
				{
					if( !err.IsWarning )
					{
						assembly = null;
						return false;
					}
				}
			}
#else
			if( results.Errors.Count > 0 ) {
				foreach( CompilerError err in results.Errors ) {
					if ( !err.IsWarning ) {
						assembly = null;
						return false;
					}
				}
			}
#endif

			if( cache && Path.GetFileName( path ) == "Data.bin" )
			{
				try
				{
					byte[] hashCode = GetHashCode( path, files, debug );

					using( FileStream fs = new FileStream( "Data/Data.hash", FileMode.Create, FileAccess.Write, FileShare.None ) )
					{
						using( BinaryWriter bin = new BinaryWriter( fs ) )
						{
							bin.Write( hashCode, 0, hashCode.Length );
						}
					}
				}
				catch
				{
				}
			}

			assembly = Assembly.LoadFrom( path );
			return true;
		}

		private static readonly Regex m_CscErrorRegex = new Regex(
			@"^(?<file>.+?)\((?<line>\d+),(?<col>\d+)\):\s+(?<level>error|warning|錯誤|警告)\s+(?<code>[A-Z]+\d+):\s+(?<text>.*)$",
			RegexOptions.Compiled | RegexOptions.IgnoreCase );

		private static int RunRoslynCsc( string cscPath, string rspPath, CompilerResults results )
		{
			ProcessStartInfo psi = new ProcessStartInfo
			{
				FileName = cscPath,
				Arguments = string.Format( "@\"{0}\"", rspPath ),
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8
			};

			using( Process proc = Process.Start( psi ) )
			{
				string stdout = proc.StandardOutput.ReadToEnd();
				string stderr = proc.StandardError.ReadToEnd();
				proc.WaitForExit();

				ParseCscOutput( stdout, results );
				ParseCscOutput( stderr, results );

				if( proc.ExitCode != 0 && results.Errors.Count == 0 )
				{
					if( !string.IsNullOrEmpty( stdout ) )
						Console.WriteLine( stdout );
					if( !string.IsNullOrEmpty( stderr ) )
						Console.WriteLine( stderr );
				}

				return proc.ExitCode;
			}
		}

		private static void ParseCscOutput( string output, CompilerResults results )
		{
			if( string.IsNullOrEmpty( output ) )
				return;

			string[] lines = output.Split( new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries );
			foreach( string line in lines )
			{
				Match m = m_CscErrorRegex.Match( line );
				if( m.Success )
				{
					string level = m.Groups["level"].Value;
					CompilerError err = new CompilerError(
						m.Groups["file"].Value.Trim(),
						int.Parse( m.Groups["line"].Value ),
						int.Parse( m.Groups["col"].Value ),
						m.Groups["code"].Value,
						m.Groups["text"].Value
					);
					err.IsWarning =
						string.Equals( level, "warning", StringComparison.OrdinalIgnoreCase ) ||
						string.Equals( level, "警告", StringComparison.OrdinalIgnoreCase );
					results.Errors.Add( err );
				}
				else
				{
					if( line.IndexOf( "error ", StringComparison.OrdinalIgnoreCase ) >= 0 ||
						line.IndexOf( "錯誤", StringComparison.OrdinalIgnoreCase ) >= 0 )
						results.Errors.Add( new CompilerError( null, 0, 0, "CSC", line ) );
				}
			}
		}

		public static void Display( CompilerResults results )
		{
			if( results.Errors.Count > 0 )
			{
				Dictionary<string, List<CompilerError>> errors = new Dictionary<string, List<CompilerError>>( results.Errors.Count, StringComparer.OrdinalIgnoreCase );
				Dictionary<string, List<CompilerError>> warnings = new Dictionary<string, List<CompilerError>>( results.Errors.Count, StringComparer.OrdinalIgnoreCase );

				foreach( CompilerError e in results.Errors )
				{
					string file = e.FileName;

					// Ridiculous. FileName is null if the warning/error is internally generated in csc.
					if ( string.IsNullOrEmpty( file ) ) {
						Console.WriteLine( "ScriptCompiler: {0}: {1}", e.ErrorNumber, e.ErrorText );
						continue;
					}

					Dictionary<string, List<CompilerError>> table = (e.IsWarning ? warnings : errors);

					List<CompilerError> list = null;
					table.TryGetValue( file, out list );

					if( list == null )
						table[file] = list = new List<CompilerError>();

					list.Add( e );
				}

				if( errors.Count > 0 )
					Console.WriteLine( "failed ({0} errors, {1} warnings)", errors.Count, warnings.Count );

				string scriptRoot = Path.GetFullPath( Path.Combine( Core.BaseDirectory, "Data/Scripts" + Path.DirectorySeparatorChar ) );
				Uri scriptRootUri = new Uri( scriptRoot );

				Utility.PushColor( ConsoleColor.Yellow );

				if( warnings.Count > 0 )
					Console.WriteLine( "Warnings:" );

				foreach( KeyValuePair<string, List<CompilerError>> kvp in warnings )
				{
					string fileName = kvp.Key;
					List<CompilerError> list = kvp.Value;

					string fullPath = Path.GetFullPath( fileName );
					string usedPath = Uri.UnescapeDataString( scriptRootUri.MakeRelativeUri( new Uri( fullPath ) ).OriginalString );

					Console.WriteLine( " + {0}:", usedPath );

					Utility.PushColor( ConsoleColor.DarkYellow );

					foreach( CompilerError e in list )
						Console.WriteLine( "    {0}: Line {1}: {3}", e.ErrorNumber, e.Line, e.Column, e.ErrorText );

					Utility.PopColor();
				}

				Utility.PopColor();

				Utility.PushColor( ConsoleColor.Red );

				if( errors.Count > 0 )
					Console.WriteLine( "Errors:" );

				foreach( KeyValuePair<string, List<CompilerError>> kvp in errors )
				{
					string fileName = kvp.Key;
					List<CompilerError> list = kvp.Value;

					string fullPath = Path.GetFullPath( fileName );
					string usedPath = Uri.UnescapeDataString( scriptRootUri.MakeRelativeUri( new Uri( fullPath ) ).OriginalString );

					Console.WriteLine( " + {0}:", usedPath );

					Utility.PushColor( ConsoleColor.DarkRed );

					foreach( CompilerError e in list )
						Console.WriteLine( "    {0}: Line {1}: {3}", e.ErrorNumber, e.Line, e.Column, e.ErrorText );

					Utility.PopColor();
				}

				Utility.PopColor();
			}
		}

		public static void DeleteFiles( string mask )
		{
			try
			{
				string[] files = Directory.GetFiles( Path.Combine( Core.BaseDirectory, "Data" ), mask );

				foreach( string file in files )
				{
					try { File.Delete( file ); }
					catch { }
				}
			}
			catch
			{
			}
		}

		private delegate CompilerResults Compiler( bool debug );

		public static bool Compile()
		{
			return Compile( false );
		}

		public static bool Compile( bool debug )
		{
			return Compile( debug, true );
		}

		public static bool Compile( bool debug, bool cache )
		{
			EnsureDirectory( "Data/" );

			if( m_AdditionalReferences.Count > 0 )
				m_AdditionalReferences.Clear();

			List<Assembly> assemblies = new List<Assembly>();

			Assembly assembly;

			if( CompileCSScripts( debug, cache, out assembly ) )
			{
				if( assembly != null )
				{
					assemblies.Add( assembly );
				}
			}
			else
			{
				return false;
			}

			if( assemblies.Count == 0 )
			{
				return false;
			}

			m_Assemblies = assemblies.ToArray();

			Stopwatch watch = Stopwatch.StartNew();
			
			Core.VerifySerialization();
			
			watch.Stop();

			return true;
		}

		public static void Invoke( string method )
		{
			List<MethodInfo> invoke = new List<MethodInfo>();

			for( int a = 0; a < m_Assemblies.Length; ++a )
			{
				Type[] types = m_Assemblies[a].GetTypes();

				for( int i = 0; i < types.Length; ++i )
				{
					MethodInfo m = types[i].GetMethod( method, BindingFlags.Static | BindingFlags.Public );

					if( m != null )
						invoke.Add( m );
				}
			}

			invoke.Sort( new CallPriorityComparer() );

			for( int i = 0; i < invoke.Count; ++i )
				invoke[i].Invoke( null, null );
		}

		private static Dictionary<Assembly, TypeCache> m_TypeCaches = new Dictionary<Assembly, TypeCache>();
		private static TypeCache m_NullCache;

		public static TypeCache GetTypeCache( Assembly asm )
		{
			if( asm == null )
			{
				if( m_NullCache == null )
					m_NullCache = new TypeCache( null );

				return m_NullCache;
			}

			TypeCache c = null;
			m_TypeCaches.TryGetValue( asm, out c );

			if( c == null )
				m_TypeCaches[asm] = c = new TypeCache( asm );

			return c;
		}

		public static string GetUnusedPath( string name )
		{
			string path = Path.Combine( Core.BaseDirectory, String.Format( "Data/{0}.bin", name ) );

			for( int i = 2; File.Exists( path ) && i <= 1000; ++i )
				path = Path.Combine( Core.BaseDirectory, String.Format( "Data/{0}.{1}.bin", name, i ) );

			return path;
		}

		public static Type FindTypeByFullName( string fullName )
		{
			return FindTypeByFullName( fullName, true );
		}

		public static Type FindTypeByFullName( string fullName, bool ignoreCase )
		{
			Type type = null;

			for( int i = 0; type == null && i < m_Assemblies.Length; ++i )
				type = GetTypeCache( m_Assemblies[i] ).GetTypeByFullName( fullName, ignoreCase );

			if( type == null )
				type = GetTypeCache( Core.Assembly ).GetTypeByFullName( fullName, ignoreCase );

			return type;
		}

		public static Type FindTypeByName( string name )
		{
			return FindTypeByName( name, true );
		}

		public static Type FindTypeByName( string name, bool ignoreCase )
		{
			Type type = null;

			for( int i = 0; type == null && i < m_Assemblies.Length; ++i )
				type = GetTypeCache( m_Assemblies[i] ).GetTypeByName( name, ignoreCase );

			if( type == null )
				type = GetTypeCache( Core.Assembly ).GetTypeByName( name, ignoreCase );

			return type;
		}

		public static void EnsureDirectory( string dir )
		{
			string path = Path.Combine( Core.BaseDirectory, dir );

			if( !Directory.Exists( path ) )
				Directory.CreateDirectory( path );
		}

		public static string[] GetScripts( string filter )
		{
			List<string> list = new List<string>();

            GetScripts(list, Path.Combine(Core.BaseDirectory, "Info/Scripts"), filter);
            GetScripts( list, Path.Combine( Core.BaseDirectory, "Source/Scripts" ), filter );

			return list.ToArray();
		}

		public static void GetScripts( List<string> list, string path, string filter )
		{
			foreach( string dir in Directory.GetDirectories( path ) )
				GetScripts( list, dir, filter );

			list.AddRange( Directory.GetFiles( path, filter ) );
		}
	}

	public class TypeCache
	{
		private Type[] m_Types;
		private TypeTable m_Names, m_FullNames;

		public Type[] Types { get { return m_Types; } }
		public TypeTable Names { get { return m_Names; } }
		public TypeTable FullNames { get { return m_FullNames; } }

		public Type GetTypeByName( string name, bool ignoreCase )
		{
			return m_Names.Get( name, ignoreCase );
		}

		public Type GetTypeByFullName( string fullName, bool ignoreCase )
		{
			return m_FullNames.Get( fullName, ignoreCase );
		}

		public TypeCache( Assembly asm )
		{
			if( asm == null )
				m_Types = Type.EmptyTypes;
			else
				m_Types = asm.GetTypes();

			m_Names = new TypeTable( m_Types.Length );
			m_FullNames = new TypeTable( m_Types.Length );

			Type typeofTypeAliasAttribute = typeof( TypeAliasAttribute );

			for( int i = 0; i < m_Types.Length; ++i )
			{
				Type type = m_Types[i];

				m_Names.Add( type.Name, type );
				m_FullNames.Add( type.FullName, type );

				if( type.IsDefined( typeofTypeAliasAttribute, false ) )
				{
					object[] attrs = type.GetCustomAttributes( typeofTypeAliasAttribute, false );

					if( attrs != null && attrs.Length > 0 )
					{
						TypeAliasAttribute attr = attrs[0] as TypeAliasAttribute;

						if( attr != null )
						{
							for( int j = 0; j < attr.Aliases.Length; ++j )
								m_FullNames.Add( attr.Aliases[j], type );
						}
					}
				}
			}
		}
	}

	public class TypeTable
	{
		private Dictionary<string, Type> m_Sensitive, m_Insensitive;

		public void Add( string key, Type type )
		{
			m_Sensitive[key] = type;
			m_Insensitive[key] = type;
		}

		public Type Get( string key, bool ignoreCase )
		{
			Type t = null;

			if( ignoreCase )
				m_Insensitive.TryGetValue( key, out t );
			else
				m_Sensitive.TryGetValue( key, out t );

			return t;
		}

		public TypeTable( int capacity )
		{
			m_Sensitive = new Dictionary<string, Type>( capacity );
			m_Insensitive = new Dictionary<string, Type>( capacity, StringComparer.OrdinalIgnoreCase );
		}
	}
}
