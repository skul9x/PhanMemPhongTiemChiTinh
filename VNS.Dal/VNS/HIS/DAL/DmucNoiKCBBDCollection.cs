using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class DmucNoiKCBBDCollection : ActiveList<DmucNoiKCBBD, DmucNoiKCBBDCollection>
	{
		// Token: 0x060008FB RID: 2299 RVA: 0x0001E6CC File Offset: 0x0001C8CC
		public DmucNoiKCBBDCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucNoiKCBBD dmucNoiKCBBD = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucNoiKCBBD.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucNoiKCBBD, null);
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
						base.Remove(dmucNoiKCBBD);
						break;
					}
				}
			}
			return this;
		}
	}
}
