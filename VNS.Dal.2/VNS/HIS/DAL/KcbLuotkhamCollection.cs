using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F2 RID: 242
	[Serializable]
	public class KcbLuotkhamCollection : ActiveList<KcbLuotkham, KcbLuotkhamCollection>
	{
		// Token: 0x06002084 RID: 8324 RVA: 0x0007C398 File Offset: 0x0007A598
		public KcbLuotkhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbLuotkham kcbLuotkham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbLuotkham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbLuotkham, null);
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
						base.Remove(kcbLuotkham);
						break;
					}
				}
			}
			return this;
		}
	}
}
