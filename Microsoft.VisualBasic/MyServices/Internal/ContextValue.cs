using System;
using System.ComponentModel;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace Microsoft.VisualBasic.MyServices.Internal
{
	/// <summary>
	///               This class supports My in Visual Basic.
	///           </summary>
	/// <typeparam name="T">
	///               The type of the object to store.
	///           </typeparam>
	// Token: 0x020000DD RID: 221
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextValue<T>
	{
		/// <summary>
		///               This class supports My in Visual Basic.
		///           </summary>
		// Token: 0x0600087C RID: 2172 RVA: 0x0003E25C File Offset: 0x0003D25C
		public ContextValue()
		{
			this.m_ContextKey = Guid.NewGuid().ToString();
		}

		/// <summary>
		///               This property supports My in Visual Basic.
		///           </summary>
		/// <returns>
		///               The value associated with this class.
		///           </returns>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0003E288 File Offset: 0x0003D288
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0003E2C8 File Offset: 0x0003D2C8
		public T Value
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return (T)((object)httpContext.Items[this.m_ContextKey]);
				}
				return (T)((object)CallContext.GetData(this.m_ContextKey));
			}
			set
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					httpContext.Items[this.m_ContextKey] = value;
				}
				else
				{
					CallContext.SetData(this.m_ContextKey, value);
				}
			}
		}

		// Token: 0x0400067F RID: 1663
		private string m_ContextKey;
	}
}
