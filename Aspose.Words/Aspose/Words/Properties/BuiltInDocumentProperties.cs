using System;
using System.Collections;
using System.Collections.Specialized;
using Aspose.Words.NS013;
using Aspose.Words.NS025;

namespace Aspose.Words.Properties
{
	// Token: 0x02000638 RID: 1592
	public class BuiltInDocumentProperties : DocumentPropertyCollection
	{
		// Token: 0x06003D2A RID: 15658 RVA: 0x00142570 File Offset: 0x00140770
		internal BuiltInDocumentProperties()
		{
		}

		// Token: 0x06003D2B RID: 15659 RVA: 0x00142578 File Offset: 0x00140778
		static BuiltInDocumentProperties()
		{
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 2, "Title", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 3, "Subject", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 4, "Author", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 5, "Keywords", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 6, "Comments", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 7, "Template", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 8, "LastSavedBy", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 9, "RevisionNumber", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 10, "TotalEditingTime", PropertyType.Double));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 11, "LastPrinted", PropertyType.DateTime));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 12, "CreateTime", PropertyType.DateTime));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 13, "LastSavedTime", PropertyType.DateTime));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 14, "Pages", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 15, "Words", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 16, "Characters", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 19, "Security", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000346, 18, "NameOfApplication", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 2, "Category", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 3, "Format", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 4, "Bytes", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 5, "Lines", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 6, "Paragraphs", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 7, "Slides", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 8, "Notes", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 9, "HiddenSlides", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 10, "MultimediaClips", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 11, "ScaleCrop", PropertyType.Boolean));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 12, "HeadingPairs", PropertyType.ObjectArray));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 13, "TitlesOfParts", PropertyType.StringArray));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 14, "Manager", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 15, "Company", PropertyType.String));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 16, "LinksUpToDate", PropertyType.Boolean));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 17, "CharactersWithSpaces", PropertyType.Number));
			BuiltInDocumentProperties.f001f0f.Add(new c0000a9(enum0000a5.f000347, 23, "Version", PropertyType.Number));
			BuiltInDocumentProperties.f001f0e = CollectionsUtil.CreateCaseInsensitiveHashtable();
			BuiltInDocumentProperties.f001f0e.Add("Last Author", "LastSavedBy");
			BuiltInDocumentProperties.f001f0e.Add("Revision Number", "RevisionNumber");
			BuiltInDocumentProperties.f001f0e.Add("Total Editing Time", "TotalEditingTime");
			BuiltInDocumentProperties.f001f0e.Add("Last Print Date", "LastPrinted");
			BuiltInDocumentProperties.f001f0e.Add("Creation Date", "CreateTime");
			BuiltInDocumentProperties.f001f0e.Add("Last Save Time", "LastSavedTime");
			BuiltInDocumentProperties.f001f0e.Add("Number of Pages", "Pages");
			BuiltInDocumentProperties.f001f0e.Add("Number of Words", "Words");
			BuiltInDocumentProperties.f001f0e.Add("Number of Characters", "Characters");
			BuiltInDocumentProperties.f001f0e.Add("Application Name", "NameOfApplication");
			BuiltInDocumentProperties.f001f0e.Add("Number of Bytes", "Bytes");
			BuiltInDocumentProperties.f001f0e.Add("Number of Lines", "Lines");
			BuiltInDocumentProperties.f001f0e.Add("Number of Paragraphs", "Paragraphs");
		}

		// Token: 0x17000E3E RID: 3646
		public override DocumentProperty this[string name]
		{
			get
			{
				c0001c3.m000651(name, "name");
				string text = (string)BuiltInDocumentProperties.f001f0e[name];
				if (text == null)
				{
					text = name;
				}
				DocumentProperty documentProperty = base[text];
				if (documentProperty == null)
				{
					c0000a9 c0000a = BuiltInDocumentProperties.m001399(name);
					if (c0000a != null)
					{
						documentProperty = base.m000063(c0000a.f000352, c0000a.f000012, c0000a.f000353, c0000a.p000060);
					}
				}
				return documentProperty;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06003D2D RID: 15661 RVA: 0x00142A48 File Offset: 0x00140C48
		// (set) Token: 0x06003D2E RID: 15662 RVA: 0x00142A5C File Offset: 0x00140C5C
		public string Author
		{
			get
			{
				return this["Author"].ToString();
			}
			set
			{
				this["Author"].Value = value;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x00142A70 File Offset: 0x00140C70
		// (set) Token: 0x06003D30 RID: 15664 RVA: 0x00142A84 File Offset: 0x00140C84
		public int Bytes
		{
			get
			{
				return this["Bytes"].ToInt();
			}
			set
			{
				this["Bytes"].Value = value;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06003D31 RID: 15665 RVA: 0x00142A9C File Offset: 0x00140C9C
		// (set) Token: 0x06003D32 RID: 15666 RVA: 0x00142AB0 File Offset: 0x00140CB0
		public int Characters
		{
			get
			{
				return this["Characters"].ToInt();
			}
			set
			{
				this["Characters"].Value = value;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06003D33 RID: 15667 RVA: 0x00142AC8 File Offset: 0x00140CC8
		// (set) Token: 0x06003D34 RID: 15668 RVA: 0x00142ADC File Offset: 0x00140CDC
		public int CharactersWithSpaces
		{
			get
			{
				return this["CharactersWithSpaces"].ToInt();
			}
			set
			{
				this["CharactersWithSpaces"].Value = value;
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06003D35 RID: 15669 RVA: 0x00142AF4 File Offset: 0x00140CF4
		// (set) Token: 0x06003D36 RID: 15670 RVA: 0x00142B08 File Offset: 0x00140D08
		public string Comments
		{
			get
			{
				return this["Comments"].ToString();
			}
			set
			{
				this["Comments"].Value = value;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003D37 RID: 15671 RVA: 0x00142B1C File Offset: 0x00140D1C
		// (set) Token: 0x06003D38 RID: 15672 RVA: 0x00142B30 File Offset: 0x00140D30
		public string Category
		{
			get
			{
				return this["Category"].ToString();
			}
			set
			{
				this["Category"].Value = value;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003D39 RID: 15673 RVA: 0x00142B44 File Offset: 0x00140D44
		// (set) Token: 0x06003D3A RID: 15674 RVA: 0x00142B58 File Offset: 0x00140D58
		public string Company
		{
			get
			{
				return this["Company"].ToString();
			}
			set
			{
				this["Company"].Value = value;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06003D3B RID: 15675 RVA: 0x00142B6C File Offset: 0x00140D6C
		// (set) Token: 0x06003D3C RID: 15676 RVA: 0x00142B80 File Offset: 0x00140D80
		public DateTime CreatedTime
		{
			get
			{
				return this["CreateTime"].ToDateTime();
			}
			set
			{
				this["CreateTime"].Value = value;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06003D3D RID: 15677 RVA: 0x00142B98 File Offset: 0x00140D98
		// (set) Token: 0x06003D3E RID: 15678 RVA: 0x00142BAC File Offset: 0x00140DAC
		public string Keywords
		{
			get
			{
				return this["Keywords"].ToString();
			}
			set
			{
				this["Keywords"].Value = value;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06003D3F RID: 15679 RVA: 0x00142BC0 File Offset: 0x00140DC0
		// (set) Token: 0x06003D40 RID: 15680 RVA: 0x00142BD4 File Offset: 0x00140DD4
		public DateTime LastPrinted
		{
			get
			{
				return this["LastPrinted"].ToDateTime();
			}
			set
			{
				this["LastPrinted"].Value = value;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003D41 RID: 15681 RVA: 0x00142BEC File Offset: 0x00140DEC
		// (set) Token: 0x06003D42 RID: 15682 RVA: 0x00142C00 File Offset: 0x00140E00
		public string LastSavedBy
		{
			get
			{
				return this["LastSavedBy"].ToString();
			}
			set
			{
				this["LastSavedBy"].Value = value;
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003D43 RID: 15683 RVA: 0x00142C14 File Offset: 0x00140E14
		// (set) Token: 0x06003D44 RID: 15684 RVA: 0x00142C28 File Offset: 0x00140E28
		public DateTime LastSavedTime
		{
			get
			{
				return this["LastSavedTime"].ToDateTime();
			}
			set
			{
				this["LastSavedTime"].Value = value;
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003D45 RID: 15685 RVA: 0x00142C40 File Offset: 0x00140E40
		// (set) Token: 0x06003D46 RID: 15686 RVA: 0x00142C54 File Offset: 0x00140E54
		public int Lines
		{
			get
			{
				return this["Lines"].ToInt();
			}
			set
			{
				this["Lines"].Value = value;
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003D47 RID: 15687 RVA: 0x00142C6C File Offset: 0x00140E6C
		// (set) Token: 0x06003D48 RID: 15688 RVA: 0x00142C80 File Offset: 0x00140E80
		public bool LinksUpToDate
		{
			get
			{
				return this["LinksUpToDate"].ToBool();
			}
			set
			{
				this["LinksUpToDate"].Value = value;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06003D49 RID: 15689 RVA: 0x00142C98 File Offset: 0x00140E98
		// (set) Token: 0x06003D4A RID: 15690 RVA: 0x00142CAC File Offset: 0x00140EAC
		public string Manager
		{
			get
			{
				return this["Manager"].ToString();
			}
			set
			{
				this["Manager"].Value = value;
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06003D4B RID: 15691 RVA: 0x00142CC0 File Offset: 0x00140EC0
		// (set) Token: 0x06003D4C RID: 15692 RVA: 0x00142CD4 File Offset: 0x00140ED4
		public string NameOfApplication
		{
			get
			{
				return this["NameOfApplication"].ToString();
			}
			set
			{
				this["NameOfApplication"].Value = value;
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06003D4D RID: 15693 RVA: 0x00142CE8 File Offset: 0x00140EE8
		// (set) Token: 0x06003D4E RID: 15694 RVA: 0x00142CFC File Offset: 0x00140EFC
		public int Pages
		{
			get
			{
				return this["Pages"].ToInt();
			}
			set
			{
				this["Pages"].Value = value;
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06003D4F RID: 15695 RVA: 0x00142D14 File Offset: 0x00140F14
		// (set) Token: 0x06003D50 RID: 15696 RVA: 0x00142D28 File Offset: 0x00140F28
		public int Paragraphs
		{
			get
			{
				return this["Paragraphs"].ToInt();
			}
			set
			{
				this["Paragraphs"].Value = value;
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06003D51 RID: 15697 RVA: 0x00142D40 File Offset: 0x00140F40
		// (set) Token: 0x06003D52 RID: 15698 RVA: 0x00142D54 File Offset: 0x00140F54
		public int RevisionNumber
		{
			get
			{
				return this["RevisionNumber"].ToInt();
			}
			set
			{
				this["RevisionNumber"].Value = value;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06003D53 RID: 15699 RVA: 0x00142D6C File Offset: 0x00140F6C
		// (set) Token: 0x06003D54 RID: 15700 RVA: 0x00142D80 File Offset: 0x00140F80
		public DocumentSecurity Security
		{
			get
			{
				return (DocumentSecurity)this["Security"].ToInt();
			}
			set
			{
				this["Security"].Value = (int)value;
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06003D55 RID: 15701 RVA: 0x00142D98 File Offset: 0x00140F98
		// (set) Token: 0x06003D56 RID: 15702 RVA: 0x00142DAC File Offset: 0x00140FAC
		public string Subject
		{
			get
			{
				return this["Subject"].ToString();
			}
			set
			{
				this["Subject"].Value = value;
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06003D57 RID: 15703 RVA: 0x00142DC0 File Offset: 0x00140FC0
		// (set) Token: 0x06003D58 RID: 15704 RVA: 0x00142DD4 File Offset: 0x00140FD4
		public string Template
		{
			get
			{
				return this["Template"].ToString();
			}
			set
			{
				this["Template"].Value = value;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06003D59 RID: 15705 RVA: 0x00142DE8 File Offset: 0x00140FE8
		// (set) Token: 0x06003D5A RID: 15706 RVA: 0x00142DFC File Offset: 0x00140FFC
		public string Title
		{
			get
			{
				return this["Title"].ToString();
			}
			set
			{
				this["Title"].Value = value;
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06003D5B RID: 15707 RVA: 0x00142E10 File Offset: 0x00141010
		// (set) Token: 0x06003D5C RID: 15708 RVA: 0x00142E24 File Offset: 0x00141024
		public double TotalEditingTime
		{
			get
			{
				return this["TotalEditingTime"].ToDouble();
			}
			set
			{
				this["TotalEditingTime"].Value = value;
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06003D5D RID: 15709 RVA: 0x00142E3C File Offset: 0x0014103C
		// (set) Token: 0x06003D5E RID: 15710 RVA: 0x00142E50 File Offset: 0x00141050
		public int Version
		{
			get
			{
				return this["Version"].ToInt();
			}
			set
			{
				this["Version"].Value = value;
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06003D5F RID: 15711 RVA: 0x00142E68 File Offset: 0x00141068
		// (set) Token: 0x06003D60 RID: 15712 RVA: 0x00142E7C File Offset: 0x0014107C
		public int Words
		{
			get
			{
				return this["Words"].ToInt();
			}
			set
			{
				this["Words"].Value = value;
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06003D61 RID: 15713 RVA: 0x00142E94 File Offset: 0x00141094
		// (set) Token: 0x06003D62 RID: 15714 RVA: 0x00142EAC File Offset: 0x001410AC
		public object[] HeadingPairs
		{
			get
			{
				return (object[])this["HeadingPairs"].Value;
			}
			set
			{
				this["HeadingPairs"].Value = value;
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06003D63 RID: 15715 RVA: 0x00142EC0 File Offset: 0x001410C0
		// (set) Token: 0x06003D64 RID: 15716 RVA: 0x00142ED8 File Offset: 0x001410D8
		public string[] TitlesOfParts
		{
			get
			{
				return (string[])this["TitlesOfParts"].Value;
			}
			set
			{
				this["TitlesOfParts"].Value = value;
			}
		}

		// Token: 0x06003D65 RID: 15717 RVA: 0x00142EEC File Offset: 0x001410EC
		internal static string m000346(int p0, enum0000a5 p1)
		{
			for (int i = 0; i < BuiltInDocumentProperties.f001f0f.Count; i++)
			{
				c0000a9 c0000a = (c0000a9)BuiltInDocumentProperties.f001f0f[i];
				if (c0000a.f000012 == p0 && c0000a.f000352 == p1)
				{
					return c0000a.f000353;
				}
			}
			return null;
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x00142F3C File Offset: 0x0014113C
		private static c0000a9 m001399(string p0)
		{
			for (int i = 0; i < BuiltInDocumentProperties.f001f0f.Count; i++)
			{
				c0000a9 c0000a = (c0000a9)BuiltInDocumentProperties.f001f0f[i];
				if (string.Compare(c0000a.f000353, p0, true) == 0)
				{
					return c0000a;
				}
			}
			return null;
		}

		// Token: 0x04002C26 RID: 11302
		private static readonly Hashtable f001f0e;

		// Token: 0x04002C27 RID: 11303
		private static readonly ArrayList f001f0f = new ArrayList();
	}
}
