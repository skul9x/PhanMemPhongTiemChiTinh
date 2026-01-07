using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002DB RID: 731
	[Serializable]
	public class Xml1917Collection : ActiveList<Xml1917, Xml1917Collection>
	{
		// Token: 0x06005C06 RID: 23558 RVA: 0x00173B24 File Offset: 0x00171D24
		public Xml1917Collection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				Xml1917 xml = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = xml.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(xml, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(xml);
						break;
					}
				}
			}
			return this;
		}
	}
}
