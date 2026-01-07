using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class DmucDichvuclCollection : ActiveList<DmucDichvucl, DmucDichvuclCollection>
	{
		// Token: 0x0600038E RID: 910 RVA: 0x0000BF5C File Offset: 0x0000A15C
		public DmucDichvuclCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDichvucl dmucDichvucl = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDichvucl.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDichvucl, null);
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
						base.Remove(dmucDichvucl);
						break;
					}
				}
			}
			return this;
		}
	}
}
