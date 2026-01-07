using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002E3 RID: 739
	[Serializable]
	public class Xml3917Collection : ActiveList<Xml3917, Xml3917Collection>
	{
		// Token: 0x06005D56 RID: 23894 RVA: 0x0017904C File Offset: 0x0017724C
		public Xml3917Collection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				Xml3917 xml = base[i];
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
