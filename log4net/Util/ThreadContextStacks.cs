using System;

namespace log4net.Util
{
	// Token: 0x02000002 RID: 2
	public sealed class ThreadContextStacks
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		internal ThreadContextStacks(ContextPropertiesBase properties)
		{
			this.m_properties = properties;
		}

		// Token: 0x17000001 RID: 1
		public ThreadContextStack this[string key]
		{
			get
			{
				object obj = this.m_properties[key];
				ThreadContextStack threadContextStack;
				if (obj == null)
				{
					threadContextStack = new ThreadContextStack();
					this.m_properties[key] = threadContextStack;
				}
				else
				{
					threadContextStack = (obj as ThreadContextStack);
					if (threadContextStack == null)
					{
						string text = SystemInfo.NullText;
						try
						{
							text = obj.ToString();
						}
						catch
						{
						}
						LogLog.Error(string.Concat(new string[]
						{
							"ThreadContextStacks: Request for stack named [",
							key,
							"] failed because a property with the same name exists which is a [",
							obj.GetType().Name,
							"] with value [",
							text,
							"]"
						}));
						threadContextStack = new ThreadContextStack();
					}
				}
				return threadContextStack;
			}
		}

		// Token: 0x04000001 RID: 1
		private readonly ContextPropertiesBase m_properties;
	}
}
