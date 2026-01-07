using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EA RID: 234
	[Serializable]
	public class KcbLichsuInphoiBhytCollection : ActiveList<KcbLichsuInphoiBhyt, KcbLichsuInphoiBhytCollection>
	{
		// Token: 0x06001FCD RID: 8141 RVA: 0x0007A1CC File Offset: 0x000783CC
		public KcbLichsuInphoiBhytCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbLichsuInphoiBhyt kcbLichsuInphoiBhyt = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbLichsuInphoiBhyt.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbLichsuInphoiBhyt, null);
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
						base.Remove(kcbLichsuInphoiBhyt);
						break;
					}
				}
			}
			return this;
		}
	}
}
