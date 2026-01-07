using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000040 RID: 64
	internal class ParameterFieldValueInfo
	{
		// Token: 0x0600036C RID: 876 RVA: 0x00018464 File Offset: 0x00017464
		public ParameterFieldValueInfo()
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00018481 File Offset: 0x00017481
		public ParameterFieldValueInfo(string displayText, object paramValue)
		{
			this._displayText = displayText;
			this._value = paramValue;
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000184AC File Offset: 0x000174AC
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000184C4 File Offset: 0x000174C4
		public string Text
		{
			get
			{
				if (this._displayText == null || this._displayText.Length == 0)
				{
					if (this._value != null)
					{
						return this._value.ToString();
					}
				}
				return this._displayText;
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0001851C File Offset: 0x0001751C
		public override string ToString()
		{
			return this.Text;
		}

		// Token: 0x04000236 RID: 566
		private string _displayText = string.Empty;

		// Token: 0x04000237 RID: 567
		private object _value = null;
	}
}
