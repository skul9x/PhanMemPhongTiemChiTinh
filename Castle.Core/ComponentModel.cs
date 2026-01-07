using System;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;
using Castle.Core.Configuration;

namespace Castle.Core
{
	// Token: 0x0200003F RID: 63
	[DebuggerDisplay("{Implementation} / {Service}")]
	[Serializable]
	public sealed class ComponentModel : GraphNode
	{
		// Token: 0x0600018E RID: 398 RVA: 0x00003987 File Offset: 0x00002987
		public ComponentModel(string name, Type service, Type implementation)
		{
			this.name = name;
			this.service = service;
			this.implementation = implementation;
			this.lifestyleType = LifestyleType.Undefined;
			this.inspectionBehavior = PropertiesInspectionBehavior.Undefined;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000039B2 File Offset: 0x000029B2
		// (set) Token: 0x06000190 RID: 400 RVA: 0x000039BA File Offset: 0x000029BA
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000039C3 File Offset: 0x000029C3
		// (set) Token: 0x06000192 RID: 402 RVA: 0x000039CB File Offset: 0x000029CB
		public Type Service
		{
			get
			{
				return this.service;
			}
			set
			{
				this.service = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000039D4 File Offset: 0x000029D4
		// (set) Token: 0x06000194 RID: 404 RVA: 0x000039DC File Offset: 0x000029DC
		public Type Implementation
		{
			get
			{
				return this.implementation;
			}
			set
			{
				this.implementation = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000039E5 File Offset: 0x000029E5
		// (set) Token: 0x06000196 RID: 406 RVA: 0x000039ED File Offset: 0x000029ED
		public bool RequiresGenericArguments
		{
			get
			{
				return this.requiresGenericArguments;
			}
			set
			{
				this.requiresGenericArguments = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000197 RID: 407 RVA: 0x000039F8 File Offset: 0x000029F8
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00003A40 File Offset: 0x00002A40
		public IDictionary ExtendedProperties
		{
			get
			{
				lock (this)
				{
					if (this.extended == null)
					{
						this.extended = new HybridDictionary();
					}
				}
				return this.extended;
			}
			set
			{
				this.extended = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00003A4C File Offset: 0x00002A4C
		public ConstructorCandidateCollection Constructors
		{
			get
			{
				lock (this)
				{
					if (this.constructors == null)
					{
						this.constructors = new ConstructorCandidateCollection();
					}
				}
				return this.constructors;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00003A94 File Offset: 0x00002A94
		public PropertySetCollection Properties
		{
			get
			{
				lock (this)
				{
					if (this.properties == null)
					{
						this.properties = new PropertySetCollection();
					}
				}
				return this.properties;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00003ADC File Offset: 0x00002ADC
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00003AE4 File Offset: 0x00002AE4
		public IConfiguration Configuration
		{
			get
			{
				return this.configuration;
			}
			set
			{
				this.configuration = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00003AF0 File Offset: 0x00002AF0
		public LifecycleStepCollection LifecycleSteps
		{
			get
			{
				lock (this)
				{
					if (this.lifecycleSteps == null)
					{
						this.lifecycleSteps = new LifecycleStepCollection();
					}
				}
				return this.lifecycleSteps;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00003B38 File Offset: 0x00002B38
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00003B40 File Offset: 0x00002B40
		public LifestyleType LifestyleType
		{
			get
			{
				return this.lifestyleType;
			}
			set
			{
				this.lifestyleType = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00003B49 File Offset: 0x00002B49
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00003B51 File Offset: 0x00002B51
		public PropertiesInspectionBehavior InspectionBehavior
		{
			get
			{
				return this.inspectionBehavior;
			}
			set
			{
				this.inspectionBehavior = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00003B5A File Offset: 0x00002B5A
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00003B62 File Offset: 0x00002B62
		public Type CustomLifestyle
		{
			get
			{
				return this.customLifestyle;
			}
			set
			{
				this.customLifestyle = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00003B6B File Offset: 0x00002B6B
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00003B73 File Offset: 0x00002B73
		public Type CustomComponentActivator
		{
			get
			{
				return this.customComponentActivator;
			}
			set
			{
				this.customComponentActivator = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00003B7C File Offset: 0x00002B7C
		public InterceptorReferenceCollection Interceptors
		{
			get
			{
				lock (this)
				{
					if (this.interceptors == null)
					{
						this.interceptors = new InterceptorReferenceCollection();
					}
				}
				return this.interceptors;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00003BC4 File Offset: 0x00002BC4
		public ParameterModelCollection Parameters
		{
			get
			{
				lock (this)
				{
					if (this.parameters == null)
					{
						this.parameters = new ParameterModelCollection();
					}
				}
				return this.parameters;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00003C0C File Offset: 0x00002C0C
		public DependencyModelCollection Dependencies
		{
			get
			{
				lock (this)
				{
					if (this.dependencies == null)
					{
						this.dependencies = new DependencyModelCollection();
					}
				}
				return this.dependencies;
			}
		}

		// Token: 0x04000042 RID: 66
		public const string SkipRegistration = "skip.registration";

		// Token: 0x04000043 RID: 67
		private string name;

		// Token: 0x04000044 RID: 68
		private Type service;

		// Token: 0x04000045 RID: 69
		private Type implementation;

		// Token: 0x04000046 RID: 70
		[NonSerialized]
		private IDictionary extended;

		// Token: 0x04000047 RID: 71
		private LifestyleType lifestyleType;

		// Token: 0x04000048 RID: 72
		private PropertiesInspectionBehavior inspectionBehavior;

		// Token: 0x04000049 RID: 73
		private Type customLifestyle;

		// Token: 0x0400004A RID: 74
		private Type customComponentActivator;

		// Token: 0x0400004B RID: 75
		private DependencyModelCollection dependencies;

		// Token: 0x0400004C RID: 76
		private ConstructorCandidateCollection constructors;

		// Token: 0x0400004D RID: 77
		private PropertySetCollection properties;

		// Token: 0x0400004E RID: 78
		private LifecycleStepCollection lifecycleSteps;

		// Token: 0x0400004F RID: 79
		private ParameterModelCollection parameters;

		// Token: 0x04000050 RID: 80
		private IConfiguration configuration;

		// Token: 0x04000051 RID: 81
		private InterceptorReferenceCollection interceptors;

		// Token: 0x04000052 RID: 82
		private bool requiresGenericArguments;
	}
}
