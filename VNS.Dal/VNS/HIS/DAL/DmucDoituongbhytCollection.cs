using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class DmucDoituongbhytCollection : ActiveList<DmucDoituongbhyt, DmucDoituongbhytCollection>
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x00011758 File Offset: 0x0000F958
		public DmucDoituongbhytCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDoituongbhyt dmucDoituongbhyt = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDoituongbhyt.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDoituongbhyt, null);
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
						base.Remove(dmucDoituongbhyt);
						break;
					}
				}
			}
			return this;
		}
	}
}
