using System;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Common
{
	// Token: 0x0200001E RID: 30
	public class JanusCustomProperty : IJanusXmlLayoutsSupport
	{
		// Token: 0x06000209 RID: 521 RVA: 0x00018FC0 File Offset: 0x00017FC0
		public JanusCustomProperty() : this(null, global::a.a(""), null)
		{
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00018FD4 File Offset: 0x00017FD4
		public JanusCustomProperty(string name, object propertyValue) : this(null, name, propertyValue)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00018FDF File Offset: 0x00017FDF
		internal JanusCustomProperty(JanusCustomPropertyCollection owner, string name, object propertyValue)
		{
			this.a = name;
			this.a = propertyValue;
			this.a = owner;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00018FFC File Offset: 0x00017FFC
		internal JanusCustomPropertyCollection a()
		{
			return this.a;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00019004 File Offset: 0x00018004
		internal void a(JanusCustomPropertyCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0001900D File Offset: 0x0001800D
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00019015 File Offset: 0x00018015
		public string Name
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						throw new InvalidOperationException(global::a.a("ᒷᓊᓖᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓒᓗᓌᓎᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00019044 File Offset: 0x00018044
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0001904C File Offset: 0x0001804C
		public object Value
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00019058 File Offset: 0x00018058
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			string typeName = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), typeof(string), global::a.a(""));
			if (typeName == global::a.a(""))
			{
				this.a = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
				return;
			}
			this.a = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
			try
			{
				this.a = PropertyValue.ConvertValue((string)this.a, Type.GetType(typeName));
			}
			catch
			{
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00019144 File Offset: 0x00018144
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			if (this.a != null && this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒷᓊᓖᓎ"), this.a);
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					writer.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒿᓊᓕᓞᓎ"), this.a);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000191C8 File Offset: 0x000181C8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000215 RID: 533 RVA: 0x000191CB File Offset: 0x000181CB
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000216 RID: 534 RVA: 0x000191CE File Offset: 0x000181CE
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400021A RID: 538
		private string a;

		// Token: 0x0400021B RID: 539
		private object a;

		// Token: 0x0400021C RID: 540
		private JanusCustomPropertyCollection a;
	}
}
