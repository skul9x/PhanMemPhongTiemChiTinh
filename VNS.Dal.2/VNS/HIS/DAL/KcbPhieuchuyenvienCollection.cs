using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public class KcbPhieuchuyenvienCollection : ActiveList<KcbPhieuchuyenvien, KcbPhieuchuyenvienCollection>
	{
		// Token: 0x060021CE RID: 8654 RVA: 0x00082488 File Offset: 0x00080688
		public KcbPhieuchuyenvienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbPhieuchuyenvien kcbPhieuchuyenvien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbPhieuchuyenvien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbPhieuchuyenvien, null);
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
						base.Remove(kcbPhieuchuyenvien);
						break;
					}
				}
			}
			return this;
		}
	}
}
