using System;

namespace System.Web.Http
{
	/// <summary>Represents an attribute that is used for the name of an action.</summary>
	// Token: 0x02000039 RID: 57
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class ActionNameAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ActionNameAttribute" /> class.</summary>
		/// <param name="name">The name of the action.</param>
		// Token: 0x06000144 RID: 324 RVA: 0x0000692D File Offset: 0x00004B2D
		public ActionNameAttribute(string name)
		{
			this.Name = name;
		}

		/// <summary>Gets or sets the name of the action.</summary>
		/// <returns>The name of the action.</returns>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000693C File Offset: 0x00004B3C
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00006944 File Offset: 0x00004B44
		public string Name { get; private set; }
	}
}
