using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace FileEncodingIndicator
{
	internal sealed class EncodingMargin : IWpfTextViewMargin
	{
		private readonly ITextDocument _document;
		private readonly TextBlock _label;
		private bool _disposed;
		private int _refreshVersion;

		public EncodingMargin(ITextDocument document)
		{
			_document = document;
			_label = new TextBlock
			{
				Margin = new Thickness(8, 0, 8, 0),
				VerticalAlignment = VerticalAlignment.Center
			};
			_label.SetResourceReference(TextBlock.ForegroundProperty, EnvironmentColors.ToolWindowTextBrushKey);

			RefreshLabel();
			_document.EncodingChanged += OnDocumentChanged;
			_document.FileActionOccurred += OnDocumentChanged;
		}

		public FrameworkElement VisualElement => _label;

		public double MarginSize => _label.ActualWidth;

		public bool Enabled => !_disposed;

		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			return marginName == nameof(EncodingMargin) ? this : null;
		}

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}

			_disposed = true;
			_document.EncodingChanged -= OnDocumentChanged;
			_document.FileActionOccurred -= OnDocumentChanged;
		}

		private void OnDocumentChanged(object sender, EventArgs e)
		{
			if (_label.Dispatcher.CheckAccess())
			{
				RefreshLabel();
			}
			else
			{
				_ = _label.Dispatcher.BeginInvoke(new Action(RefreshLabel));
			}
		}

		private void RefreshLabel()
		{
			if (_disposed)
			{
				return;
			}

			Encoding encoding = _document.Encoding;
			int refreshVersion = ++_refreshVersion;
			string visualStudioEncoding = $"{encoding.EncodingName} (code page {encoding.CodePage})";
			SetLabel(GetDisplayName(encoding), visualStudioEncoding);
			if (encoding.IsSingleByte)
			{
				_ = ApplySavedEncodingAsync(_document.FilePath, visualStudioEncoding, refreshVersion);
			}
		}

		private async Task ApplySavedEncodingAsync(string filePath, string visualStudioEncoding, int refreshVersion)
		{
			var label = await Task.Run(() => SavedFileEncoding.GetLabel(filePath)).ConfigureAwait(false);
			if (!label.HasValue)
			{
				return;
			}

			await _label.Dispatcher.InvokeAsync(() =>
			{
				if (!_disposed && refreshVersion == _refreshVersion)
				{
					SetLabel(label.Value.Name, $"{label.Value.Explanation} Visual Studio: {visualStudioEncoding}");
				}
			});
		}

		private void SetLabel(string name, string tooltip)
		{
			_label.Text = name;
			AutomationProperties.SetName(_label, $"File encoding: {name}");
			_label.ToolTip = tooltip;
		}

		private static string GetDisplayName(Encoding encoding)
		{
			switch (encoding.CodePage)
			{
				case 65001:
					return encoding.GetPreamble().Length == 0 ? "UTF-8" : "UTF-8 with BOM";
				case 1200:
					return "UTF-16 LE";
				case 1201:
					return "UTF-16 BE";
				case 12000:
					return "UTF-32 LE";
				case 12001:
					return "UTF-32 BE";
				default:
					string name = encoding.WebName;
					return name.StartsWith("iso-", StringComparison.Ordinal) ||
						   name.StartsWith("utf-", StringComparison.Ordinal)
						? name.ToUpperInvariant()
						: name;
			}
		}
	}
}

