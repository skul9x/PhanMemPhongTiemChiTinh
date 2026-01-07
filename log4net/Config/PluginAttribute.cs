using System;
using log4net.Core;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000039 RID: 57
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public sealed class PluginAttribute : Attribute, IPluginFactory
	{
		// Token: 0x0600017A RID: 378 RVA: 0x00004D0A File Offset: 0x00003D0A
		public PluginAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00004D19 File Offset: 0x00003D19
		public PluginAttribute(Type type)
		{
			this.m_type = type;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00004D28 File Offset: 0x00003D28
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00004D30 File Offset: 0x00003D30
		public Type Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00004D39 File Offset: 0x00003D39
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00004D41 File Offset: 0x00003D41
		public string TypeName
		{
			get
			{
				return this.m_typeName;
			}
			set
			{
				this.m_typeName = value;
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00004D4C File Offset: 0x00003D4C
		public IPlugin CreatePlugin()
		{
			Type type = this.m_type;
			if (this.m_type == null)
			{
				type = SystemInfo.GetTypeFromString(this.m_typeName, true, true);
			}
			if (!typeof(IPlugin).IsAssignableFrom(type))
			{
				throw new LogException("Plugin type [" + type.FullName + "] does not implement the log4net.IPlugin interface");
			}
			return (IPlugin)Activator.CreateInstance(type);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00004DB0 File Offset: 0x00003DB0
		public override string ToString()
		{
			if (this.m_type != null)
			{
				return "PluginAttribute[Type=" + this.m_type.FullName + "]";
			}
			return "PluginAttribute[Type=" + this.m_typeName + "]";
		}

		// Token: 0x0400006E RID: 110
		private string m_typeName;

		// Token: 0x0400006F RID: 111
		private Type m_type;
	}
}
