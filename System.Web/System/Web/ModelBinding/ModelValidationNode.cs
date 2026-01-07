using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200067E RID: 1662
	public sealed class ModelValidationNode
	{
		// Token: 0x060050B1 RID: 20657 RVA: 0x0011612C File Offset: 0x0011432C
		public ModelValidationNode(ModelMetadata modelMetadata, string modelStateKey) : this(modelMetadata, modelStateKey, null)
		{
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x00116138 File Offset: 0x00114338
		public ModelValidationNode(ModelMetadata modelMetadata, string modelStateKey, IEnumerable<ModelValidationNode> childNodes)
		{
			if (modelMetadata == null)
			{
				throw new ArgumentNullException("modelMetadata");
			}
			if (modelStateKey == null)
			{
				throw new ArgumentNullException("modelStateKey");
			}
			this.ModelMetadata = modelMetadata;
			this.ModelStateKey = modelStateKey;
			this.ChildNodes = ((childNodes != null) ? childNodes.ToList<ModelValidationNode>() : new List<ModelValidationNode>());
		}

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x060050B3 RID: 20659 RVA: 0x0011618B File Offset: 0x0011438B
		// (set) Token: 0x060050B4 RID: 20660 RVA: 0x00116193 File Offset: 0x00114393
		public ICollection<ModelValidationNode> ChildNodes { get; private set; }

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x060050B5 RID: 20661 RVA: 0x0011619C File Offset: 0x0011439C
		// (set) Token: 0x060050B6 RID: 20662 RVA: 0x001161A4 File Offset: 0x001143A4
		public ModelMetadata ModelMetadata { get; private set; }

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x060050B7 RID: 20663 RVA: 0x001161AD File Offset: 0x001143AD
		// (set) Token: 0x060050B8 RID: 20664 RVA: 0x001161B5 File Offset: 0x001143B5
		public string ModelStateKey { get; private set; }

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x060050B9 RID: 20665 RVA: 0x001161BE File Offset: 0x001143BE
		// (set) Token: 0x060050BA RID: 20666 RVA: 0x001161C6 File Offset: 0x001143C6
		public bool ValidateAllProperties { get; set; }

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x060050BB RID: 20667 RVA: 0x001161CF File Offset: 0x001143CF
		// (set) Token: 0x060050BC RID: 20668 RVA: 0x001161D7 File Offset: 0x001143D7
		public bool SuppressValidation { get; set; }

		// Token: 0x1400012D RID: 301
		// (add) Token: 0x060050BD RID: 20669 RVA: 0x001161E0 File Offset: 0x001143E0
		// (remove) Token: 0x060050BE RID: 20670 RVA: 0x00116218 File Offset: 0x00114418
		public event EventHandler<ModelValidatedEventArgs> Validated;

		// Token: 0x1400012E RID: 302
		// (add) Token: 0x060050BF RID: 20671 RVA: 0x00116250 File Offset: 0x00114450
		// (remove) Token: 0x060050C0 RID: 20672 RVA: 0x00116288 File Offset: 0x00114488
		public event EventHandler<ModelValidatingEventArgs> Validating;

		// Token: 0x060050C1 RID: 20673 RVA: 0x001162C0 File Offset: 0x001144C0
		public void CombineWith(ModelValidationNode otherNode)
		{
			if (otherNode != null && !otherNode.SuppressValidation)
			{
				this.Validated += otherNode.Validated;
				this.Validating += otherNode.Validating;
				foreach (ModelValidationNode item in otherNode.ChildNodes)
				{
					this.ChildNodes.Add(item);
				}
			}
		}

		// Token: 0x060050C2 RID: 20674 RVA: 0x00116338 File Offset: 0x00114538
		private void OnValidated(ModelValidatedEventArgs e)
		{
			EventHandler<ModelValidatedEventArgs> validated = this.Validated;
			if (validated != null)
			{
				validated(this, e);
			}
		}

		// Token: 0x060050C3 RID: 20675 RVA: 0x00116358 File Offset: 0x00114558
		private void OnValidating(ModelValidatingEventArgs e)
		{
			EventHandler<ModelValidatingEventArgs> validating = this.Validating;
			if (validating != null)
			{
				validating(this, e);
			}
		}

		// Token: 0x060050C4 RID: 20676 RVA: 0x00116378 File Offset: 0x00114578
		private object TryConvertContainerToMetadataType(ModelValidationNode parentNode)
		{
			if (parentNode != null)
			{
				object model = parentNode.ModelMetadata.Model;
				if (model != null)
				{
					Type containerType = this.ModelMetadata.ContainerType;
					if (containerType != null && containerType.IsInstanceOfType(model))
					{
						return model;
					}
				}
			}
			return null;
		}

		// Token: 0x060050C5 RID: 20677 RVA: 0x001163B8 File Offset: 0x001145B8
		public void Validate(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			this.Validate(modelBindingExecutionContext, null);
		}

		// Token: 0x060050C6 RID: 20678 RVA: 0x001163C4 File Offset: 0x001145C4
		public void Validate(ModelBindingExecutionContext modelBindingExecutionContext, ModelValidationNode parentNode)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			if (this.SuppressValidation)
			{
				return;
			}
			ModelValidatingEventArgs modelValidatingEventArgs = new ModelValidatingEventArgs(modelBindingExecutionContext, parentNode);
			this.OnValidating(modelValidatingEventArgs);
			if (modelValidatingEventArgs.Cancel)
			{
				return;
			}
			this.ValidateChildren(modelBindingExecutionContext);
			this.ValidateThis(modelBindingExecutionContext, parentNode);
			ModelValidatedEventArgs e = new ModelValidatedEventArgs(modelBindingExecutionContext, parentNode);
			this.OnValidated(e);
		}

		// Token: 0x060050C7 RID: 20679 RVA: 0x00116420 File Offset: 0x00114620
		private void ValidateChildren(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			foreach (ModelValidationNode modelValidationNode in this.ChildNodes)
			{
				modelValidationNode.Validate(modelBindingExecutionContext, this);
			}
			if (this.ValidateAllProperties)
			{
				this.ValidateProperties(modelBindingExecutionContext);
			}
		}

		// Token: 0x060050C8 RID: 20680 RVA: 0x00116480 File Offset: 0x00114680
		private void ValidateProperties(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			ModelStateDictionary modelState = modelBindingExecutionContext.ModelState;
			object model = this.ModelMetadata.Model;
			ModelMetadata metadataForType = ModelMetadataProviders.Current.GetMetadataForType(() => model, this.ModelMetadata.ModelType);
			foreach (ModelMetadata modelMetadata in metadataForType.Properties)
			{
				string text = ModelBinderUtil.CreatePropertyModelName(this.ModelStateKey, modelMetadata.PropertyName);
				if (modelState.IsValidField(text))
				{
					foreach (ModelValidator modelValidator in modelMetadata.GetValidators(modelBindingExecutionContext))
					{
						foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(model))
						{
							string key = ModelBinderUtil.CreatePropertyModelName(text, modelValidationResult.MemberName);
							modelState.AddModelError(key, modelValidationResult.Message);
						}
					}
				}
			}
		}

		// Token: 0x060050C9 RID: 20681 RVA: 0x001165CC File Offset: 0x001147CC
		private void ValidateThis(ModelBindingExecutionContext modelBindingExecutionContext, ModelValidationNode parentNode)
		{
			ModelStateDictionary modelState = modelBindingExecutionContext.ModelState;
			if (!modelState.IsValidField(this.ModelStateKey))
			{
				return;
			}
			object container = this.TryConvertContainerToMetadataType(parentNode);
			foreach (ModelValidator modelValidator in this.ModelMetadata.GetValidators(modelBindingExecutionContext))
			{
				foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(container))
				{
					string key = ModelBinderUtil.CreatePropertyModelName(this.ModelStateKey, modelValidationResult.MemberName);
					modelState.AddModelError(key, modelValidationResult.Message);
				}
			}
		}
	}
}
