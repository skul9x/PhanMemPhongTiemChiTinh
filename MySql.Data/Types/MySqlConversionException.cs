using System;

namespace MySql.Data.Types
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public class MySqlConversionException : Exception
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x0001B57B File Offset: 0x0001A57B
		public MySqlConversionException(string msg) : base(msg)
		{
		}
	}
}
