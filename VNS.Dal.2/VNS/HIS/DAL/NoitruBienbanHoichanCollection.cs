using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016E RID: 366
	[Serializable]
	public class NoitruBienbanHoichanCollection : ActiveList<NoitruBienbanHoichan, NoitruBienbanHoichanCollection>
	{
		// Token: 0x060031E2 RID: 12770 RVA: 0x000BEAFC File Offset: 0x000BCCFC
		public NoitruBienbanHoichanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruBienbanHoichan noitruBienbanHoichan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruBienbanHoichan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruBienbanHoichan, null);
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
						base.Remove(noitruBienbanHoichan);
						break;
					}
				}
			}
			return this;
		}
	}
}
