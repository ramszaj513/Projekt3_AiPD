using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using projekt3_aipd.Services;
using projekt3_aipd.Models;

namespace projekt3_aipd
{

    public partial class Form1 : Form
    {

        private readonly SpeakerVerificationService _verificationService;

        private string _testFilePath;

        public Form1()
        {
            InitializeComponent();

            _verificationService = new SpeakerVerificationService();

            chkVad.Checked = _verificationService.Extractor.ApplyVad;
            chkDelta.Checked = _verificationService.Extractor.AppendDeltas;
            nudStaticW.Value = (decimal)_verificationService.StaticWeight;
            nudDeltaW.Value = (decimal)_verificationService.DeltaWeight;
            nudDeltaDeltaW.Value = (decimal)_verificationService.DeltaDeltaWeight;
        }

        private void ChkVad_CheckedChanged(object sender, EventArgs e)
        {
            if (_verificationService != null)
            {
                _verificationService.Extractor.ApplyVad = chkVad.Checked;
            }
        }

        private void ChkDelta_CheckedChanged(object sender, EventArgs e)
        {
            if (_verificationService != null)
            {
                _verificationService.Extractor.AppendDeltas = chkDelta.Checked;
            }
        }

        private void NudStaticW_ValueChanged(object sender, EventArgs e)
        {
            if (_verificationService != null)
            {
                _verificationService.StaticWeight = (double)nudStaticW.Value;
            }
        }

        private void NudDeltaW_ValueChanged(object sender, EventArgs e)
        {
            if (_verificationService != null)
            {
                _verificationService.DeltaWeight = (double)nudDeltaW.Value;
            }
        }

        private void NudDeltaDeltaW_ValueChanged(object sender, EventArgs e)
        {
            if (_verificationService != null)
            {
                _verificationService.DeltaDeltaWeight = (double)nudDeltaDeltaW.Value;
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                _verificationService.RefreshDatabase();
                MessageBox.Show("Baza referencyjna została zaktualizowana według nowych parametrów.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_verificationService.ReferenceDatabase.Count > 0)
                {
                    var firstRef = _verificationService.ReferenceDatabase[0];
                    DrawSpectrogram(plotRefMfcc, firstRef.MfccMatrix, $"Referencja: {firstRef.FileName}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas odświeżania bazy: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void BtnLoadReference_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Wybierz pliki referencyjne WAV";
                ofd.Filter = "Pliki WAV|*.wav|Wszystkie pliki|*.*";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        Application.DoEvents();

                        var features = _verificationService.AddReferenceFiles(ofd.FileNames);

                        foreach (var f in features)
                        {
                            lstReferenceFiles.Items.Add(f.ToString());
                        }

                        lblReferenceCount.Text =
                            $"Załadowane pliki: {_verificationService.ReferenceDatabase.Count}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Błąd podczas ładowania plików referencyjnych:\n\n{ex.Message}",
                            "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        this.Cursor = Cursors.Default;
                    }
                }
            }
        }

        private void BtnClearReference_Click(object sender, EventArgs e)
        {
            if (_verificationService.ReferenceDatabase.Count == 0)
            {
                MessageBox.Show("Baza referencyjna jest już pusta.",
                    "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                "Czy na pewno chcesz wyczyścić całą bazę referencyjną?",
                "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _verificationService.ClearReferenceDatabase();
                lstReferenceFiles.Items.Clear();
                lblReferenceCount.Text = "Załadowane pliki: 0";
            }
        }

        private void BtnLoadTestFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Wybierz plik testowy WAV";
                ofd.Filter = "Pliki WAV|*.wav|Wszystkie pliki|*.*";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _testFilePath = ofd.FileName;
                    lblTestFileName.Text = $"Plik testowy: {Path.GetFileName(_testFilePath)}";

                    var fileInfo = new FileInfo(_testFilePath);
                    lblTestFileInfo.Text = $"Rozmiar: {fileInfo.Length / 1024.0:F1} KB";

                    ResetResults();
                }
            }
        }

        private void BtnRunVerification_Click(object sender, EventArgs e)
        {

            if (_verificationService.ReferenceDatabase.Count == 0)
            {
                MessageBox.Show(
                    "Baza referencyjna jest pusta!\n\nZaładuj co najmniej jeden plik referencyjny WAV.",
                    "Brak bazy referencyjnej", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_testFilePath))
            {
                MessageBox.Show(
                    "Nie załadowano pliku testowego!\n\nWybierz plik WAV do weryfikacji.",
                    "Brak pliku testowego", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                double threshold = (double)nudThreshold.Value;

                VerificationResult result = _verificationService.Verify(_testFilePath, threshold);

                DisplayResults(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Błąd podczas weryfikacji:\n\n{ex.Message}",
                    "Błąd weryfikacji", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void DisplayResults(VerificationResult result)
        {

            lblDistanceValue.Text = result.DtwDistance.ToString("F2");

            lblMatchValue.Text = $"{result.MatchPercentage:F1}%";

            if (result.IsAccepted)
            {
                lblDecisionValue.Text = "ZAAKCEPTOWANO";
                lblDecisionValue.ForeColor = Color.FromArgb(40, 167, 69);
            }
            else
            {
                lblDecisionValue.Text = "ODRZUCONO";
                lblDecisionValue.ForeColor = Color.FromArgb(220, 53, 69);
            }

            if (result.TestMfccMatrix != null)
                DrawSpectrogram(plotTestMfcc, result.TestMfccMatrix, "MFCC: Sygnał testowy");

            if (result.ReferenceMfccMatrix != null)
                DrawSpectrogram(plotRefMfcc, result.ReferenceMfccMatrix, $"MFCC: Najlepsza referencja ({result.BestMatchFileName})");
        }

        private void DrawSpectrogram(ScottPlot.FormsPlot plot, double[,] matrix, string title)
        {
            plot.Plot.Clear();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] heatMatrix = new double[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    heatMatrix[j, i] = matrix[i, j];
                }
            }

            var hm = plot.Plot.AddHeatmap(heatMatrix, ScottPlot.Drawing.Colormap.Turbo);
            hm.FlipVertically = true;

            plot.Plot.Title(title);
            plot.Plot.XAxis.Label("Czas (ramki)");
            plot.Plot.YAxis.Label("Cechy (MFCC + Δ + ΔΔ)");
            plot.Plot.Margins(0, 0);

            plot.Plot.YAxis2.Ticks(false);
            plot.Plot.XAxis2.Ticks(false);
            plot.Plot.YAxis2.Line(false);
            plot.Plot.XAxis2.Line(false);

            plot.Refresh();
        }

        private void ResetResults()
        {
            lblDistanceValue.Text = "—";
            lblMatchValue.Text = "—";
            lblDecisionValue.Text = "OCZEKIWANIE";
            lblDecisionValue.ForeColor = Color.FromArgb(108, 117, 125);

            plotTestMfcc.Plot.Clear();
            plotTestMfcc.Refresh();

            plotRefMfcc.Plot.Clear();
            plotRefMfcc.Refresh();
        }
    }
}
