using System;

namespace SubSonic
{
	/// <summary>
	/// Attribute class used to suppress "internal" properties when databinding. YMMV.
	/// </summary>
	// Token: 0x02000058 RID: 88
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class HiddenForDataBindingAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.HiddenForDataBindingAttribute" /> class.
		/// </summary>
		// Token: 0x0600047F RID: 1151 RVA: 0x00014DD0 File Offset: 0x00012FD0
		public HiddenForDataBindingAttribute()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.HiddenForDataBindingAttribute" /> class.
		/// </summary>
		/// <param name="isHidden">if set to <c>true</c> [is hidden].</param>
		// Token: 0x06000480 RID: 1152 RVA: 0x00014DD8 File Offset: 0x00012FD8
		public HiddenForDataBindingAttribute(bool isHidden)
		{
			this._isHidden = isHidden;
		}

		/// <summary>
		/// Gets a value indicating whether this instance is hidden.
		/// </summary>
		/// <value><c>true</c> if this instance is hidden; otherwise, <c>false</c>.</value>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00014DE7 File Offset: 0x00012FE7
		public bool IsHidden
		{
			get
			{
				return this._isHidden;
			}
		}

		// Token: 0x04000292 RID: 658
		private readonly bool _isHidden;
	}
}
