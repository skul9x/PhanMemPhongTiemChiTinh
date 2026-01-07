using System;
using System.Xml;
using Castle.Core.Resource;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x0200001C RID: 28
	public interface IXmlProcessorEngine
	{
		// Token: 0x06000096 RID: 150
		void AddNodeProcessor(Type type);

		// Token: 0x06000097 RID: 151
		void DispatchProcessAll(IXmlProcessorNodeList nodeList);

		// Token: 0x06000098 RID: 152
		void DispatchProcessCurrent(IXmlProcessorNodeList nodeList);

		// Token: 0x06000099 RID: 153
		void AddProperty(XmlElement element);

		// Token: 0x0600009A RID: 154
		bool HasProperty(string name);

		// Token: 0x0600009B RID: 155
		XmlElement GetProperty(string name);

		// Token: 0x0600009C RID: 156
		bool HasFlag(string flag);

		// Token: 0x0600009D RID: 157
		void AddFlag(string flag);

		// Token: 0x0600009E RID: 158
		void RemoveFlag(string flag);

		// Token: 0x0600009F RID: 159
		void PushResource(IResource resource);

		// Token: 0x060000A0 RID: 160
		IResource GetResource(string uri);

		// Token: 0x060000A1 RID: 161
		void PopResource();

		// Token: 0x060000A2 RID: 162
		bool HasSpecialProcessor(XmlNode node);
	}
}
