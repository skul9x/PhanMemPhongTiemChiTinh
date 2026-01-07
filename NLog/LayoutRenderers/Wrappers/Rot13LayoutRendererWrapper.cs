using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Decodes text "encrypted" with ROT-13.
	/// </summary>
	/// <remarks>
	/// See <a href="http://en.wikipedia.org/wiki/ROT13">http://en.wikipedia.org/wiki/ROT13</a>.
	/// </remarks>
	// Token: 0x020000CB RID: 203
	[AppDomainFixedOutput]
	[LayoutRenderer("rot13")]
	[ThreadAgnostic]
	public sealed class Rot13LayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the layout to be wrapped.
		/// </summary>
		/// <value>The layout to be wrapped.</value>
		/// <remarks>This variable is for backwards compatibility</remarks>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000D33D File Offset: 0x0000B53D
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x0000D345 File Offset: 0x0000B545
		public Layout Text
		{
			get
			{
				return base.Inner;
			}
			set
			{
				base.Inner = value;
			}
		}

		/// <summary>
		/// Encodes/Decodes ROT-13-encoded string.
		/// </summary>
		/// <param name="encodedValue">The string to be encoded/decoded.</param>
		/// <returns>Encoded/Decoded text.</returns>
		// Token: 0x060004B2 RID: 1202 RVA: 0x0000D350 File Offset: 0x0000B550
		public static string DecodeRot13(string encodedValue)
		{
			if (encodedValue == null)
			{
				return null;
			}
			char[] array = encodedValue.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Rot13LayoutRendererWrapper.DecodeRot13Char(array[i]);
			}
			return new string(array);
		}

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x060004B3 RID: 1203 RVA: 0x0000D388 File Offset: 0x0000B588
		protected override string Transform(string text)
		{
			return Rot13LayoutRendererWrapper.DecodeRot13(text);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000D390 File Offset: 0x0000B590
		private static char DecodeRot13Char(char c)
		{
			if (c >= 'A' && c <= 'M')
			{
				return 'N' + (c - 'A');
			}
			if (c >= 'a' && c <= 'm')
			{
				return 'n' + (c - 'a');
			}
			if (c >= 'N' && c <= 'Z')
			{
				return 'A' + (c - 'N');
			}
			if (c >= 'n' && c <= 'z')
			{
				return 'a' + (c - 'n');
			}
			return c;
		}
	}
}
