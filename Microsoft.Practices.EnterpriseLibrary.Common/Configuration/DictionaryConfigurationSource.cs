using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000026 RID: 38
	public class DictionaryConfigurationSource : IConfigurationSource
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00003B54 File Offset: 0x00002B54
		public DictionaryConfigurationSource()
		{
			this.sections = new Dictionary<string, ConfigurationSection>();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003B72 File Offset: 0x00002B72
		public ConfigurationSection GetSection(string sectionName)
		{
			if (this.sections.ContainsKey(sectionName))
			{
				return this.sections[sectionName];
			}
			return null;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003B90 File Offset: 0x00002B90
		public void Add(string name, ConfigurationSection section)
		{
			this.sections.Add(name, section);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003B9F File Offset: 0x00002B9F
		public bool Remove(string name)
		{
			return this.sections.Remove(name);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00003BAD File Offset: 0x00002BAD
		public void Remove(IConfigurationParameter removeParameter, string sectionName)
		{
			this.Remove(sectionName);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003BB7 File Offset: 0x00002BB7
		public bool Contains(string name)
		{
			return this.sections.ContainsKey(name);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003BC5 File Offset: 0x00002BC5
		public void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection)
		{
			this.Add(sectionName, configurationSection);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00003BCF File Offset: 0x00002BCF
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			this.eventHandlers.AddHandler(sectionName, handler);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003BDE File Offset: 0x00002BDE
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			this.eventHandlers.RemoveHandler(sectionName, handler);
		}

		// Token: 0x04000032 RID: 50
		protected internal Dictionary<string, ConfigurationSection> sections;

		// Token: 0x04000033 RID: 51
		protected internal EventHandlerList eventHandlers = new EventHandlerList();
	}
}
