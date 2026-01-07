using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class DmucDiachinhCollection : ActiveList<DmucDiachinh, DmucDiachinhCollection>
	{
		// Token: 0x0600033D RID: 829 RVA: 0x0000B1F8 File Offset: 0x000093F8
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
