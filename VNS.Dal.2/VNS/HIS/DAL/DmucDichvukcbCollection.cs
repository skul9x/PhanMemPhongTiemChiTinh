using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class DmucDichvukcbCollection : ActiveList<DmucDichvukcb, DmucDichvukcbCollection>
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00012180 File Offset: 0x00010380
		public DmucDichvukcbCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDichvukcb dmucDichvukcb = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDichvukcb.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDichvukcb, null);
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
						base.Remove(dmucDichvukcb);
						break;
					}
				}
			}
			return this;
		}
	}
}
