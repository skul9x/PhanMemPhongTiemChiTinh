using System;
using System.IO;

namespace Castle.Core.Logging.Factories
{
	// Token: 0x02000022 RID: 34
	public abstract class AbstractExtendedLoggerFactory : MarshalByRefObject, IExtendedLoggerFactory, ILoggerFactory
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00002A8D File Offset: 0x00001A8D
		public virtual IExtendedLogger Create(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this.Create(type.FullName);
		}

		// Token: 0x0600007C RID: 124
		public abstract IExtendedLogger Create(string name);

		// Token: 0x0600007D RID: 125 RVA: 0x00002AA9 File Offset: 0x00001AA9
		public virtual IExtendedLogger Create(Type type, LoggerLevel level)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this.Create(type.FullName, level);
		}

		// Token: 0x0600007E RID: 126
		public abstract IExtendedLogger Create(string name, LoggerLevel level);

		// Token: 0x0600007F RID: 127 RVA: 0x00002AC6 File Offset: 0x00001AC6
		ILogger ILoggerFactory.Create(Type type)
		{
			return this.Create(type);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002ACF File Offset: 0x00001ACF
		ILogger ILoggerFactory.Create(string name)
		{
			return this.Create(name);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002AD8 File Offset: 0x00001AD8
		ILogger ILoggerFactory.Create(Type type, LoggerLevel level)
		{
			return this.Create(type, level);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002AE2 File Offset: 0x00001AE2
		ILogger ILoggerFactory.Create(string name, LoggerLevel level)
		{
			return this.Create(name, level);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002AEC File Offset: 0x00001AEC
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
