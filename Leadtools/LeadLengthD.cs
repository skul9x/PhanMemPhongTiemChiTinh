using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools
{
	// Token: 0x02000343 RID: 835
	[TypeConverter(typeof(LeadLengthDConverter))]
	[DataContract(Name = "LeadLengthD")]
	[Serializable]
	public struct LeadLengthD : IFormattable
	{
		// Token: 0x06000E25 RID: 3621 RVA: 0x000222F8 File Offset: 0x000216F8
		public LeadLengthD(double value)
		{
			this._value = value;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000222A0 File Offset: 0x000216A0
		public static LeadLengthD Create(double value)
		{
			return new LeadLengthD
			{
				_value = value
			};
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x000222C0 File Offset: 0x000216C0
		public LeadLengthD Clone()
		{
			return new LeadLengthD
			{
				_value = this._value
			};
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x000222E4 File Offset: 0x000216E4
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x000222F8 File Offset: 0x000216F8
		[DataMember(Name = "value", IsRequired = true, Order = 0)]
		public double Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0002253C File Offset: 0x0002193C
		[return: MarshalAs(UnmanagedType.U1)]
		public bool Equals(LeadLengthD value)
		{
			double value2 = value._value;
			double value3 = this._value;
			return LeadDoubleTools.AreClose(value3, value2);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00022358 File Offset: 0x00021758
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool Equals(object obj)
		{
			if (obj != null && obj.GetType() == typeof(LeadLengthD))
			{
				LeadLengthD leadLengthD = (LeadLengthD)obj;
				double value = this._value;
				return LeadDoubleTools.AreClose(value, leadLengthD._value);
			}
			return false;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00022518 File Offset: 0x00021918
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(LeadLengthD length1, LeadLengthD length2)
		{
			double value = length2._value;
			double value2 = length1._value;
			return LeadDoubleTools.AreClose(value2, value);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0002230C File Offset: 0x0002170C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator ==(LeadLengthD length1, LeadLengthD length2)
		{
			LeadLengthD leadLengthD = length2;
			LeadLengthD leadLengthD2 = length1;
			return LeadDoubleTools.AreClose(leadLengthD2._value, leadLengthD._value);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00022330 File Offset: 0x00021730
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool operator !=(LeadLengthD length1, LeadLengthD length2)
		{
			LeadLengthD leadLengthD = length2;
			LeadLengthD leadLengthD2 = length1;
			return ((!LeadDoubleTools.AreClose(leadLengthD2._value, leadLengthD._value)) ? 1 : 0) != 0;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0002239C File Offset: 0x0002179C
		public sealed override int GetHashCode()
		{
			double value = this._value;
			return value.GetHashCode();
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000223B8 File Offset: 0x000217B8
		public static LeadLengthD Parse(string source)
		{
			IFormatProvider invariantEnglishUS = LeadTokenizerHelper.InvariantEnglishUS;
			LeadTokenizerHelper leadTokenizerHelper = new LeadTokenizerHelper(source, invariantEnglishUS);
			string value = leadTokenizerHelper.NextTokenRequired();
			LeadLengthD result;
			result._value = Convert.ToDouble(value, invariantEnglishUS);
			leadTokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00022420 File Offset: 0x00021820
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00022408 File Offset: 0x00021808
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000223F0 File Offset: 0x000217F0
		public sealed override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00022438 File Offset: 0x00021838
		internal string ConvertToString(string format, IFormatProvider __unnamed001)
		{
			string[] values = new string[]
			{
				"{0:",
				format,
				"}"
			};
			object[] args = new object[]
			{
				this._value
			};
			return string.Format(string.Concat(values), args);
		}

		// Token: 0x04000BBB RID: 3003
		internal double _value;
	}
}
