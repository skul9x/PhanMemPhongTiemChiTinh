using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               This attribute supports My.Forms and My.WebServices in Visual Basic.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200005C RID: 92
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public sealed class MyGroupCollectionAttribute : Attribute
	{
		/// <summary>
		///               This attribute supports My.Forms and My.WebServices in Visual Basic.
		///           </summary>
		/// <param name="typeToCollect">String. Initializes the <see cref="P:Microsoft.VisualBasic.MyGroupCollectionAttribute.MyGroupName" /> property. The compiler generates accessor properties for classes that derive from this type.
		///           </param>
		/// <param name="createInstanceMethodName">String. Initializes the <see cref="P:Microsoft.VisualBasic.MyGroupCollectionAttribute.CreateMethod" /> property. Specifies the method in the class that creates the type's instances.
		///           </param>
		/// <param name="disposeInstanceMethodName">String. Initializes the <see cref="P:Microsoft.VisualBasic.MyGroupCollectionAttribute.DisposeMethod" /> property. Specifies the method in the class that disposes of the type's instances.
		///           </param>
		/// <param name="defaultInstanceAlias">String. Initializes the <see cref="P:Microsoft.VisualBasic.MyGroupCollectionAttribute.DefaultInstanceAlias" /> property. Specifies the name of the property that returns the default instance of the class.
		///           </param>
		// Token: 0x060002FF RID: 767 RVA: 0x0000F9F0 File Offset: 0x0000E9F0
		public MyGroupCollectionAttribute(string typeToCollect, string createInstanceMethodName, string disposeInstanceMethodName, string defaultInstanceAlias)
		{
			this.m_NameOfBaseTypeToCollect = typeToCollect;
			this.m_NameOfCreateMethod = createInstanceMethodName;
			this.m_NameOfDisposeMethod = disposeInstanceMethodName;
			this.m_DefaultInstanceAlias = defaultInstanceAlias;
		}

		/// <summary>
		///               This property supports My in Visual Basic.
		///           </summary>
		/// <returns>
		///               Specifies the name of the type for which the compiler generates accessor properties.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000FA18 File Offset: 0x0000EA18
		public string MyGroupName
		{
			get
			{
				return this.m_NameOfBaseTypeToCollect;
			}
		}

		/// <summary>
		///               This property supports My in Visual Basic.
		///           </summary>
		/// <returns>
		///               Specifies the method in the class that creates the type's instances.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000FA2C File Offset: 0x0000EA2C
		public string CreateMethod
		{
			get
			{
				return this.m_NameOfCreateMethod;
			}
		}

		/// <summary>
		///               This property supports My in Visual Basic.
		///           </summary>
		/// <returns>
		///               Specifies the method in the class that disposes of the type's instances.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000FA40 File Offset: 0x0000EA40
		public string DisposeMethod
		{
			get
			{
				return this.m_NameOfDisposeMethod;
			}
		}

		/// <summary>
		///               This property supports My in Visual Basic.
		///           </summary>
		/// <returns>
		///               Specifies the name of the property that returns the default instance of the class.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000FA54 File Offset: 0x0000EA54
		public string DefaultInstanceAlias
		{
			get
			{
				return this.m_DefaultInstanceAlias;
			}
		}

		// Token: 0x0400022D RID: 557
		private string m_NameOfBaseTypeToCollect;

		// Token: 0x0400022E RID: 558
		private string m_NameOfCreateMethod;

		// Token: 0x0400022F RID: 559
		private string m_NameOfDisposeMethod;

		// Token: 0x04000230 RID: 560
		private string m_DefaultInstanceAlias;
	}
}
