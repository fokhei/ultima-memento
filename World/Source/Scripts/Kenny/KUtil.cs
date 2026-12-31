using System;

namespace Server
{
    
    public static class KUtil
	{

        public static double RandomRuneChange (double change)
        {
            return KConfig.EnableRandomRune ? change : 0;
        }

    }

}