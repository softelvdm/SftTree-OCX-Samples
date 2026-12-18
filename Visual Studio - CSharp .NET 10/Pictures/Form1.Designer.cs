namespace Pictures
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        // .NET 10 replaces the legacy MainMenu/MenuItem (removed from WinForms) with MenuStrip.
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            axSftTree1 = new AxSftTreeLib80.AxSftTree();
            ((System.ComponentModel.ISupportInitialize)axSftTree1).BeginInit();
            SuspendLayout();
            // 
            // axSftTree1
            // 
            axSftTree1.Location = new System.Drawing.Point(44, 53);
            axSftTree1.Name = "axSftTree1";
            axSftTree1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("axSftTree1.OcxState");
            axSftTree1.Size = new System.Drawing.Size(506, 287);
            axSftTree1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(584, 461);
            Controls.Add(axSftTree1);
            Name = "Form1";
            Text = "Softel vdm, Inc. - Pictures Sample (.NET 10)";
            ((System.ComponentModel.ISupportInitialize)axSftTree1).EndInit();
            ResumeLayout(false);
        }

        private AxSftTreeLib80.AxSftTree axSftTree1;
    }
}
