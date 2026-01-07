using System;

namespace Castle.Facilities.TypedFactory
{
	// Token: 0x0200002B RID: 43
	public class FactoryEntry
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00004768 File Offset: 0x00003768
		public FactoryEntry(string id, Type factoryInterface, string creationMethod, string destructionMethod)
		{
			if (id == null || id.Length == 0)
			{
				throw new ArgumentNullException("id");
			}
			if (factoryInterface == null)
			{
				throw new ArgumentNullException("factoryInterface");
			}
			if (!factoryInterface.IsInterface)
			{
				throw new ArgumentException("factoryInterface must be an interface");
			}
			if (creationMethod == null || creationMethod.Length == 0)
			{
				throw new ArgumentNullException("creationMethod");
			}
			this._id = id;
			this._factoryInterface = factoryInterface;
			this._creationMethod = creationMethod;
			this._destructionMethod = destructionMethod;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000047E5 File Offset: 0x000037E5
		public string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000047ED File Offset: 0x000037ED
		public Type FactoryInterface
		{
			get
			{
				return this._factoryInterface;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000047F5 File Offset: 0x000037F5
		public string CreationMethod
		{
			get
			{
				return this._creationMethod;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000047FD File Offset: 0x000037FD
		public string DestructionMethod
		{
			get
			{
				return this._destructionMethod;
			}
		}

		// Token: 0x04000034 RID: 52
		private string _id;

		// Token: 0x04000035 RID: 53
		private string _creationMethod;

		// Token: 0x04000036 RID: 54
		private string _destructionMethod;

		// Token: 0x04000037 RID: 55
		private Type _factoryInterface;
	}
}
