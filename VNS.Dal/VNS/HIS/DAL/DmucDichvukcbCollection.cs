using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public class DmucDichvukcbCollection : ActiveList<DmucDichvukcb, DmucDichvukcbCollection>
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x0000FBD8 File Offset: 0x0000DDD8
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
