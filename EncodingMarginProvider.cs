using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace FileEncodingIndicator
{
	[Export(typeof(IWpfTextViewMarginProvider))]
	[Name(nameof(EncodingMargin))]
	[MarginContainer(PredefinedMarginNames.BottomRightCorner)]
	[Order(After = PredefinedMarginNames.LineEndingMargin)]
	[ContentType("text")]
	[TextViewRole(PredefinedTextViewRoles.PrimaryDocument)]
	internal sealed class EncodingMarginProvider : IWpfTextViewMarginProvider
	{
		private readonly ITextDocumentFactoryService _documents;

		[ImportingConstructor]
		public EncodingMarginProvider(ITextDocumentFactoryService documents)
		{
			_documents = documents;
		}

		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost textViewHost, IWpfTextViewMargin marginContainer)
		{
			ITextBuffer buffer = textViewHost.TextView.TextDataModel.DocumentBuffer;
			return _documents.TryGetTextDocument(buffer, out ITextDocument document)
				? new EncodingMargin(document)
				: null;
		}
	}
}
