using System;
using System.IO;

namespace Castle.Core.Logging
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public abstract class AbstractLoggerFactory : MarshalByRefObject, ILoggerFactory
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00002B29 File Offset: 0x00001B29
		public virtual ILogger Create(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this.Create(type.FullName);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002B45 File Offset: 0x00001B45
		public virtual ILogger Create(Type type, LoggerLevel level)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this.Create(type.FullName, level);
		}

		// Token: 0x06000087 RID: 135
		public abstract ILogger Create(string name);

		// Token: 0x06000088 RID: 136
		public abstract ILogger Create(string name, LoggerLevel level);

		// Token: 0x06000089 RID: 137 RVA: 0x00002B64 File Offset: 0x00001B64
		protected FileInfo GetConfigFile(string filename)
		{
			FileInfo result;
			if (Path.IsPathRooted(filename))
			{
				result = new FileInfo(filename);
			}
			else
			{
				result = new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename));
			}
			return result;
		}
	}
}
