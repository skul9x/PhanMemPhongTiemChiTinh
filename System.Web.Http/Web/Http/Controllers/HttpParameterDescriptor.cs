using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http.Internal;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x02000091 RID: 145
	public abstract class HttpParameterDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> class.</summary>
		// Token: 0x06000312 RID: 786 RVA: 0x0000C9DA File Offset: 0x0000ABDA
		protected HttpParameterDescriptor()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> class.</summary>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x06000313 RID: 787 RVA: 0x0000C9ED File Offset: 0x0000ABED
		protected HttpParameterDescriptor(HttpActionDescriptor actionDescriptor)
		{
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			this._actionDescriptor = actionDescriptor;
			this._configuration = this._actionDescriptor.Configuration;
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Http.HttpConfiguration" /> for the <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" />.</summary>
		/// <returns>The <see cref="T:System.Web.Http.HttpConfiguration" /> for the <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" />.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000CA26 File Offset: 0x0000AC26
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0000CA2E File Offset: 0x0000AC2E
		public HttpConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._configuration = value;
			}
		}

		/// <summary>Gets or sets the action descriptor.</summary>
		/// <returns>The action descriptor.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000CA40 File Offset: 0x0000AC40
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0000CA48 File Offset: 0x0000AC48
		public HttpActionDescriptor ActionDescriptor
		{
			get
			{
				return this._actionDescriptor;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._actionDescriptor = value;
			}
		}

		/// <summary>Gets the properties of this parameter.</summary>
		/// <returns>The properties of this parameter.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0000CA5A File Offset: 0x0000AC5A
		public ConcurrentDictionary<object, object> Properties
		{
			get
			{
				return this._properties;
			}
		}

		/// <summary>Gets the default value of the parameter.</summary>
		/// <returns>The default value of the parameter.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000CA62 File Offset: 0x0000AC62
		public virtual object DefaultValue
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the parameter.</summary>
		/// <returns>The name of the parameter.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600031A RID: 794
		public abstract string ParameterName { get; }

		/// <summary>Gets the type of the parameter.</summary>
		/// <returns>The type of the parameter.</returns>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600031B RID: 795
		public abstract Type ParameterType { get; }

		/// <summary>Gets the prefix of this parameter.</summary>
		/// <returns>The prefix of this parameter.</returns>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000CA68 File Offset: 0x0000AC68
		public virtual string Prefix
		{
			get
			{
				ParameterBindingAttribute parameterBinderAttribute = this.ParameterBinderAttribute;
				ModelBinderAttribute modelBinderAttribute = parameterBinderAttribute as ModelBinderAttribute;
				if (modelBinderAttribute == null)
				{
					return null;
				}
				return modelBinderAttribute.Name;
			}
		}

		/// <summary>Gets a value that indicates whether the parameter is optional.</summary>
		/// <returns>true if the parameter is optional; otherwise, false..</returns>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000CA8E File Offset: 0x0000AC8E
		public virtual bool IsOptional
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the parameter binding attribute.</summary>
		/// <returns>The parameter binding attribute.</returns>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000CA91 File Offset: 0x0000AC91
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0000CABC File Offset: 0x0000ACBC
		public virtual ParameterBindingAttribute ParameterBinderAttribute
		{
			get
			{
				if (this._parameterBindingAttribute == null && !this._searchedModelBinderAttribute)
				{
					this._searchedModelBinderAttribute = true;
					this._parameterBindingAttribute = this.FindParameterBindingAttribute();
				}
				return this._parameterBindingAttribute;
			}
			set
			{
				this._parameterBindingAttribute = value;
			}
		}

		/// <summary>Retrieves a collection of the custom attributes from the parameter.</summary>
		/// <returns>A collection of the custom attributes from the parameter.</returns>
		/// <typeparam name="T">The type of the custom attributes.</typeparam>
		// Token: 0x06000320 RID: 800 RVA: 0x0000CAC5 File Offset: 0x0000ACC5
		public virtual Collection<T> GetCustomAttributes<T>() where T : class
		{
			return new Collection<T>();
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000CACC File Offset: 0x0000ACCC
		private ParameterBindingAttribute FindParameterBindingAttribute()
		{
			return HttpParameterDescriptor.ChooseAttribute(this.GetCustomAttributes<ParameterBindingAttribute>()) ?? HttpParameterDescriptor.ChooseAttribute(this.ParameterType.GetCustomAttributes(false));
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000CAEE File Offset: 0x0000ACEE
		private static ParameterBindingAttribute ChooseAttribute(IList<ParameterBindingAttribute> list)
		{
			if (list.Count == 0)
			{
				return null;
			}
			if (list.Count > 1)
			{
				return new HttpParameterDescriptor.AmbiguousParameterBindingAttribute();
			}
			return list[0];
		}

		// Token: 0x040000E3 RID: 227
		private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

		// Token: 0x040000E4 RID: 228
		private ParameterBindingAttribute _parameterBindingAttribute;

		// Token: 0x040000E5 RID: 229
		private bool _searchedModelBinderAttribute;

		// Token: 0x040000E6 RID: 230
		private HttpConfiguration _configuration;

		// Token: 0x040000E7 RID: 231
		private HttpActionDescriptor _actionDescriptor;

		// Token: 0x02000092 RID: 146
		private sealed class AmbiguousParameterBindingAttribute : ParameterBindingAttribute
		{
			// Token: 0x06000323 RID: 803 RVA: 0x0000CB10 File Offset: 0x0000AD10
			public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
			{
				string message = Error.Format(SRResources.ParameterBindingConflictingAttributes, new object[]
				{
					parameter.ParameterName
				});
				return parameter.BindAsError(message);
			}
		}
	}
}
