using System;

namespace System.Windows.Forms
{
	/// <summary>Provides data for events that need a true or false answer to a question.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200033A RID: 826
	public class QuestionEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.QuestionEventArgs" /> class using a default <see cref="P:System.Windows.Forms.QuestionEventArgs.Response" /> property value of false.</summary>
		// Token: 0x0600357B RID: 13691 RVA: 0x000F2679 File Offset: 0x000F0879
		public QuestionEventArgs()
		{
			this.response = false;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.QuestionEventArgs" /> class using the specified default value for the <see cref="P:System.Windows.Forms.QuestionEventArgs.Response" /> property.</summary>
		/// <param name="response">The default value of the <see cref="P:System.Windows.Forms.QuestionEventArgs.Response" /> property.</param>
		// Token: 0x0600357C RID: 13692 RVA: 0x000F2688 File Offset: 0x000F0888
		public QuestionEventArgs(bool response)
		{
			this.response = response;
		}

		/// <summary>Gets or sets a value indicating the response to a question represented by the event.</summary>
		/// <returns>true for an affirmative response; otherwise, false. </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600357D RID: 13693 RVA: 0x000F2697 File Offset: 0x000F0897
		// (set) Token: 0x0600357E RID: 13694 RVA: 0x000F269F File Offset: 0x000F089F
		public bool Response
		{
			get
			{
				return this.response;
			}
			set
			{
				this.response = value;
			}
		}

		// Token: 0x04001F4E RID: 8014
		private bool response;
	}
}
