namespace WinFormsParamsExample
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAccessModifier1 = new Button();
            btnAccessModifier2 = new Button();
            btnReturnTypes = new Button();
            btnFlowControl = new Button();
            btnDefaultParamValue = new Button();
            btnChangeInt = new Button();
            btnChangeString = new Button();
            btnChangeObjectField = new Button();
            btnChangeObject = new Button();
            btnPassByRef = new Button();
            btnPassByOut = new Button();
            btnPassByIn = new Button();
            btnPassObjectByIn = new Button();
            SuspendLayout();
            // 
            // btnAccessModifier1
            // 
            btnAccessModifier1.Location = new Point(33, 42);
            btnAccessModifier1.Name = "btnAccessModifier1";
            btnAccessModifier1.Size = new Size(190, 29);
            btnAccessModifier1.TabIndex = 0;
            btnAccessModifier1.Text = "Access Modifiers 1";
            btnAccessModifier1.UseVisualStyleBackColor = true;
            btnAccessModifier1.Click += btnAccessModifier1_Click;
            // 
            // btnAccessModifier2
            // 
            btnAccessModifier2.Location = new Point(33, 96);
            btnAccessModifier2.Name = "btnAccessModifier2";
            btnAccessModifier2.Size = new Size(190, 29);
            btnAccessModifier2.TabIndex = 1;
            btnAccessModifier2.Text = "Access Modifiers 2";
            btnAccessModifier2.UseVisualStyleBackColor = true;
            btnAccessModifier2.Click += btnAccessModifier2_Click;
            // 
            // btnReturnTypes
            // 
            btnReturnTypes.Location = new Point(33, 216);
            btnReturnTypes.Name = "btnReturnTypes";
            btnReturnTypes.Size = new Size(190, 29);
            btnReturnTypes.TabIndex = 2;
            btnReturnTypes.Text = "Return Types";
            btnReturnTypes.UseVisualStyleBackColor = true;
            btnReturnTypes.Click += btnReturnTypes_Click;
            // 
            // btnFlowControl
            // 
            btnFlowControl.Location = new Point(33, 270);
            btnFlowControl.Name = "btnFlowControl";
            btnFlowControl.Size = new Size(190, 29);
            btnFlowControl.TabIndex = 3;
            btnFlowControl.Text = "Flow Control";
            btnFlowControl.UseVisualStyleBackColor = true;
            btnFlowControl.Click += btnFlowControl_Click;
            // 
            // btnDefaultParamValue
            // 
            btnDefaultParamValue.Location = new Point(303, 42);
            btnDefaultParamValue.Name = "btnDefaultParamValue";
            btnDefaultParamValue.Size = new Size(190, 29);
            btnDefaultParamValue.TabIndex = 4;
            btnDefaultParamValue.Text = "Default Param Values";
            btnDefaultParamValue.UseVisualStyleBackColor = true;
            btnDefaultParamValue.Click += btnDefaultParamValue_Click;
            // 
            // btnChangeInt
            // 
            btnChangeInt.Location = new Point(303, 162);
            btnChangeInt.Name = "btnChangeInt";
            btnChangeInt.Size = new Size(190, 29);
            btnChangeInt.TabIndex = 5;
            btnChangeInt.Text = "Change Int";
            btnChangeInt.UseVisualStyleBackColor = true;
            btnChangeInt.Click += btnChangeInt_Click;
            // 
            // btnChangeString
            // 
            btnChangeString.Location = new Point(303, 216);
            btnChangeString.Name = "btnChangeString";
            btnChangeString.Size = new Size(190, 29);
            btnChangeString.TabIndex = 6;
            btnChangeString.Text = "Change String";
            btnChangeString.UseVisualStyleBackColor = true;
            btnChangeString.Click += btnChangeString_Click;
            // 
            // btnChangeObjectField
            // 
            btnChangeObjectField.Location = new Point(303, 275);
            btnChangeObjectField.Name = "btnChangeObjectField";
            btnChangeObjectField.Size = new Size(190, 29);
            btnChangeObjectField.TabIndex = 7;
            btnChangeObjectField.Text = "Change Object Field";
            btnChangeObjectField.UseVisualStyleBackColor = true;
            btnChangeObjectField.Click += btnChangeObjectField_Click;
            // 
            // btnChangeObject
            // 
            btnChangeObject.Location = new Point(303, 336);
            btnChangeObject.Name = "btnChangeObject";
            btnChangeObject.Size = new Size(190, 29);
            btnChangeObject.TabIndex = 8;
            btnChangeObject.Text = "Change Object";
            btnChangeObject.UseVisualStyleBackColor = true;
            btnChangeObject.Click += btnChangeObject_Click;
            // 
            // btnPassByRef
            // 
            btnPassByRef.Location = new Point(601, 42);
            btnPassByRef.Name = "btnPassByRef";
            btnPassByRef.Size = new Size(190, 29);
            btnPassByRef.TabIndex = 9;
            btnPassByRef.Text = "Pass by ref";
            btnPassByRef.UseVisualStyleBackColor = true;
            btnPassByRef.Click += btnPassByRef_Click;
            // 
            // btnPassByOut
            // 
            btnPassByOut.Location = new Point(601, 96);
            btnPassByOut.Name = "btnPassByOut";
            btnPassByOut.Size = new Size(190, 29);
            btnPassByOut.TabIndex = 10;
            btnPassByOut.Text = "Pass by out";
            btnPassByOut.UseVisualStyleBackColor = true;
            btnPassByOut.Click += btnPassByOut_Click;
            // 
            // btnPassByIn
            // 
            btnPassByIn.Location = new Point(601, 162);
            btnPassByIn.Name = "btnPassByIn";
            btnPassByIn.Size = new Size(190, 29);
            btnPassByIn.TabIndex = 11;
            btnPassByIn.Text = "Pass by in";
            btnPassByIn.UseVisualStyleBackColor = true;
            btnPassByIn.Click += btnPassByIn_Click;
            // 
            // btnPassObjectByIn
            // 
            btnPassObjectByIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPassObjectByIn.Location = new Point(601, 216);
            btnPassObjectByIn.Name = "btnPassObjectByIn";
            btnPassObjectByIn.Size = new Size(190, 29);
            btnPassObjectByIn.TabIndex = 12;
            btnPassObjectByIn.Text = "Pass Object by in";
            btnPassObjectByIn.UseVisualStyleBackColor = true;
            btnPassObjectByIn.Click += btnPassObjectByIn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 450);
            Controls.Add(btnPassObjectByIn);
            Controls.Add(btnPassByIn);
            Controls.Add(btnPassByOut);
            Controls.Add(btnPassByRef);
            Controls.Add(btnChangeObject);
            Controls.Add(btnChangeObjectField);
            Controls.Add(btnChangeString);
            Controls.Add(btnChangeInt);
            Controls.Add(btnDefaultParamValue);
            Controls.Add(btnFlowControl);
            Controls.Add(btnReturnTypes);
            Controls.Add(btnAccessModifier2);
            Controls.Add(btnAccessModifier1);
            Name = "MainForm";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnAccessModifier1;
        private Button btnAccessModifier2;
        private Button btnReturnTypes;
        private Button btnFlowControl;
        private Button btnDefaultParamValue;
        private Button btnChangeInt;
        private Button btnChangeString;
        private Button btnChangeObjectField;
        private Button btnChangeObject;
        private Button btnPassByRef;
        private Button btnPassByOut;
        private Button btnPassByIn;
        private Button btnPassObjectByIn;
    }
}
