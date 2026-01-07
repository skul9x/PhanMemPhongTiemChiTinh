using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class DmucDiachinhCollection : ActiveList<DmucDiachinh, DmucDiachinhCollection>
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00009754 File Offset: 0x00007954
		public DmucDiachinhCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDiachinh dmucDiachinh = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDiachinh.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDiachinh, null);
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
						base.Remove(dmucDiachinh);
						break;
					}
				}
			}
			return this;
		}
	}
}
