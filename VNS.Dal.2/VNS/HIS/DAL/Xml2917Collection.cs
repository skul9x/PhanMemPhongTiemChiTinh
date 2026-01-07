using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002DF RID: 735
	[Serializable]
	public class Xml2917Collection : ActiveList<Xml2917, Xml2917Collection>
	{
		// Token: 0x06005CC3 RID: 23747 RVA: 0x00176CC4 File Offset: 0x00174EC4
		public Xml2917Collection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				Xml2917 xml = base[i];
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
