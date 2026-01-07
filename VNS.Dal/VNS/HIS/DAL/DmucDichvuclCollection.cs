using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class DmucDichvuclCollection : ActiveList<DmucDichvucl, DmucDichvuclCollection>
	{
		// Token: 0x060002FB RID: 763 RVA: 0x0000A4B8 File Offset: 0x000086B8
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
