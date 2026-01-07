using System;
using System.Collections;
using System.Globalization;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x0200000E RID: 14
	public class JanusLayoutReferenceCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004EE6 File Offset: 0x00003EE6
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004EE9 File Offset: 0x00003EE9
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ");
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004EF5 File Offset: 0x00003EF5
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004EF8 File Offset: 0x00003EF8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ") + num])
			{
				JanusLayoutReference janusLayoutReference = new JanusLayoutReference();
				propertyValue.DeserializeObject(janusLayoutReference);
				base.InnerList.Add(janusLayoutReference);
				num++;
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004F64 File Offset: 0x00003F64
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				JanusLayoutReference value = (JanusLayoutReference)obj;
				info.AddValue(global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ") + num, value);
				num++;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004FDC File Offset: 0x00003FDC
		public JanusLayoutReference Add(object instance)
		{
			return this.Add(this.a(), instance);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004FEC File Offset: 0x00003FEC
		public JanusLayoutReference Add(string referenceId, object instance)
		{
			JanusLayoutReference janusLayoutReference = new JanusLayoutReference(referenceId, instance);
			this.Add(janusLayoutReference);
			return janusLayoutReference;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005009 File Offset: 0x00004009
		public void Add(JanusLayoutReference reference)
		{
			base.InnerList.Add(reference);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005018 File Offset: 0x00004018
		public void AddRange(JanusLayoutReference[] references)
		{
			foreach (JanusLayoutReference value in references)
			{
				base.InnerList.Add(value);
			}
		}

		// Token: 0x17000035 RID: 53
		public JanusLayoutReference this[int index]
		{
			get
			{
				return (JanusLayoutReference)base.InnerList[index];
			}
		}

		// Token: 0x17000036 RID: 54
		public JanusLayoutReference this[string referenceId]
		{
			get
			{
				foreach (object obj in this)
				{
					JanusLayoutReference janusLayoutReference = (JanusLayoutReference)obj;
					if (string.Compare(janusLayoutReference.ReferenceId, referenceId, true, CultureInfo.InvariantCulture) == 0)
					{
						return janusLayoutReference;
					}
				}
				return null;
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000050C4 File Offset: 0x000040C4
		public bool Contains(string referenceId)
		{
			return this[referenceId] != null;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000050D3 File Offset: 0x000040D3
		public bool Contains(JanusLayoutReference reference)
		{
			return base.List.Contains(reference);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000050E1 File Offset: 0x000040E1
		public int IndexOf(JanusLayoutReference reference)
		{
			return base.List.IndexOf(reference);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000050F0 File Offset: 0x000040F0
		private string a()
		{
			int num = 1;
			string text = global::a.a("ᒌᓛᓎᓏᓎᓛᓎᓗᓌᓎ") + num + global::a.a("ᒌ");
			while (this.Contains(text))
			{
				num++;
				text = global::a.a("ᒌᓛᓎᓏᓎᓛᓎᓗᓌᓎ") + num + global::a.a("ᒌ");
			}
			return text;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005150 File Offset: 0x00004150
		public void Remove(string referenceId)
		{
			JanusLayoutReference janusLayoutReference = this[referenceId];
			if (janusLayoutReference != null)
			{
				base.List.Remove(janusLayoutReference);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005174 File Offset: 0x00004174
		public void CopyTo(JanusLayoutReference[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005183 File Offset: 0x00004183
		public void Remove(JanusLayoutReference reference)
		{
			this.Remove(reference);
		}
	}
}
