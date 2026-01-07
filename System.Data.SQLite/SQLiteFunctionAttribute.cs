using System;

namespace System.Data.SQLite
{
	// Token: 0x02000037 RID: 55
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
	public sealed class SQLiteFunctionAttribute : Attribute
	{
		// Token: 0x060002CD RID: 717 RVA: 0x000B24E9 File Offset: 0x000AD8E9
		public SQLiteFunctionAttribute()
		{
			this.Name = "";
			this.Arguments = -1;
			this.FuncType = FunctionType.Scalar;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002CE RID: 718 RVA: 0x000B250A File Offset: 0x000AD90A
		// (set) Token: 0x060002CF RID: 719 RVA: 0x000B2512 File Offset: 0x000AD912
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x000B251B File Offset: 0x000AD91B
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x000B2523 File Offset: 0x000AD923
		public int Arguments
		{
			get
			{
				return this._arguments;
			}
			set
			{
				this._arguments = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x000B252C File Offset: 0x000AD92C
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x000B2534 File Offset: 0x000AD934
		public FunctionType FuncType
		{
			get
			{
				return this._functionType;
			}
			set
			{
				this._functionType = value;
			}
		}

		// Token: 0x040000E1 RID: 225
		private string _name;

		// Token: 0x040000E2 RID: 226
		private int _arguments;

		// Token: 0x040000E3 RID: 227
		private FunctionType _functionType;

		// Token: 0x040000E4 RID: 228
		internal Type _instanceType;
	}
}
