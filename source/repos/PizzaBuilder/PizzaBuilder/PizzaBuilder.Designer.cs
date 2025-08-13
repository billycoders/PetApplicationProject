namespace PizzaBuilder
{
    partial class PizzaBuilder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDelivery = new System.Windows.Forms.RadioButton();
            this.lblPickup = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtSmall = new System.Windows.Forms.RadioButton();
            this.txtMedium = new System.Windows.Forms.RadioButton();
            this.txtLarge = new System.Windows.Forms.RadioButton();
            this.txtExtraLarge = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblPepperoni = new System.Windows.Forms.CheckBox();
            this.lblSausage = new System.Windows.Forms.CheckBox();
            this.lblBacon = new System.Windows.Forms.CheckBox();
            this.lblHam = new System.Windows.Forms.CheckBox();
            this.lblOnions = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblCity = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.TextBox();
            this.lblZip = new System.Windows.Forms.TextBox();
            this.lblState = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblCheese = new System.Windows.Forms.CheckBox();
            this.lblMeat = new System.Windows.Forms.CheckBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDelivery
            // 
            this.lblDelivery.AutoSize = true;
            this.lblDelivery.Location = new System.Drawing.Point(16, 37);
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.Size = new System.Drawing.Size(78, 20);
            this.lblDelivery.TabIndex = 0;
            this.lblDelivery.TabStop = true;
            this.lblDelivery.Text = "Delivery";
            this.lblDelivery.UseVisualStyleBackColor = true;
            // 
            // lblPickup
            // 
            this.lblPickup.AutoSize = true;
            this.lblPickup.Location = new System.Drawing.Point(16, 63);
            this.lblPickup.Name = "lblPickup";
            this.lblPickup.Size = new System.Drawing.Size(69, 20);
            this.lblPickup.TabIndex = 1;
            this.lblPickup.TabStop = true;
            this.lblPickup.Text = "Pickup";
            this.lblPickup.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDelivery);
            this.groupBox1.Controls.Add(this.lblPickup);
            this.groupBox1.Location = new System.Drawing.Point(27, 332);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 89);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Service";
            // 
            // txtSmall
            // 
            this.txtSmall.AutoSize = true;
            this.txtSmall.Location = new System.Drawing.Point(16, 30);
            this.txtSmall.Name = "txtSmall";
            this.txtSmall.Size = new System.Drawing.Size(62, 20);
            this.txtSmall.TabIndex = 3;
            this.txtSmall.TabStop = true;
            this.txtSmall.Text = "Small";
            this.txtSmall.UseVisualStyleBackColor = true;
            // 
            // txtMedium
            // 
            this.txtMedium.AutoSize = true;
            this.txtMedium.Location = new System.Drawing.Point(16, 56);
            this.txtMedium.Name = "txtMedium";
            this.txtMedium.Size = new System.Drawing.Size(76, 20);
            this.txtMedium.TabIndex = 4;
            this.txtMedium.TabStop = true;
            this.txtMedium.Text = "Medium";
            this.txtMedium.UseVisualStyleBackColor = true;
            // 
            // txtLarge
            // 
            this.txtLarge.AutoSize = true;
            this.txtLarge.Location = new System.Drawing.Point(16, 82);
            this.txtLarge.Name = "txtLarge";
            this.txtLarge.Size = new System.Drawing.Size(63, 20);
            this.txtLarge.TabIndex = 5;
            this.txtLarge.TabStop = true;
            this.txtLarge.Text = "Large";
            this.txtLarge.UseVisualStyleBackColor = true;
            // 
            // txtExtraLarge
            // 
            this.txtExtraLarge.AutoSize = true;
            this.txtExtraLarge.Location = new System.Drawing.Point(16, 108);
            this.txtExtraLarge.Name = "txtExtraLarge";
            this.txtExtraLarge.Size = new System.Drawing.Size(96, 20);
            this.txtExtraLarge.TabIndex = 6;
            this.txtExtraLarge.TabStop = true;
            this.txtExtraLarge.Text = "Extra Large";
            this.txtExtraLarge.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtMedium);
            this.groupBox2.Controls.Add(this.txtExtraLarge);
            this.groupBox2.Controls.Add(this.txtSmall);
            this.groupBox2.Controls.Add(this.txtLarge);
            this.groupBox2.Location = new System.Drawing.Point(519, 23);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(161, 141);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Size";
            // 
            // lblPepperoni
            // 
            this.lblPepperoni.AutoSize = true;
            this.lblPepperoni.Location = new System.Drawing.Point(6, 21);
            this.lblPepperoni.Name = "lblPepperoni";
            this.lblPepperoni.Size = new System.Drawing.Size(92, 20);
            this.lblPepperoni.TabIndex = 9;
            this.lblPepperoni.Text = "Pepperoni";
            this.lblPepperoni.UseVisualStyleBackColor = true;
            // 
            // lblSausage
            // 
            this.lblSausage.AutoSize = true;
            this.lblSausage.Location = new System.Drawing.Point(6, 47);
            this.lblSausage.Name = "lblSausage";
            this.lblSausage.Size = new System.Drawing.Size(84, 20);
            this.lblSausage.TabIndex = 10;
            this.lblSausage.Text = "Sausage";
            this.lblSausage.UseVisualStyleBackColor = true;
            // 
            // lblBacon
            // 
            this.lblBacon.AutoSize = true;
            this.lblBacon.Location = new System.Drawing.Point(6, 73);
            this.lblBacon.Name = "lblBacon";
            this.lblBacon.Size = new System.Drawing.Size(68, 20);
            this.lblBacon.TabIndex = 11;
            this.lblBacon.Text = "Bacon";
            this.lblBacon.UseVisualStyleBackColor = true;
            // 
            // lblHam
            // 
            this.lblHam.AutoSize = true;
            this.lblHam.Location = new System.Drawing.Point(6, 99);
            this.lblHam.Name = "lblHam";
            this.lblHam.Size = new System.Drawing.Size(58, 20);
            this.lblHam.TabIndex = 12;
            this.lblHam.Text = "Ham";
            this.lblHam.UseVisualStyleBackColor = true;
            // 
            // lblOnions
            // 
            this.lblOnions.Location = new System.Drawing.Point(6, 126);
            this.lblOnions.Name = "lblOnions";
            this.lblOnions.Size = new System.Drawing.Size(104, 24);
            this.lblOnions.TabIndex = 13;
            this.lblOnions.Text = "Onions";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblPepperoni);
            this.groupBox3.Controls.Add(this.lblSausage);
            this.groupBox3.Controls.Add(this.lblBacon);
            this.groupBox3.Controls.Add(this.lblHam);
            this.groupBox3.Controls.Add(this.lblOnions);
            this.groupBox3.Location = new System.Drawing.Point(519, 265);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 156);
            this.groupBox3.TabIndex = 14;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Toppings";
            // 
            // lblCity
            // 
            this.lblCity.Location = new System.Drawing.Point(61, 80);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(130, 22);
            this.lblCity.TabIndex = 15;
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(59, 21);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(130, 22);
            this.lblName.TabIndex = 16;
            // 
            // lblPhone
            // 
            this.lblPhone.Location = new System.Drawing.Point(61, 49);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(130, 22);
            this.lblPhone.TabIndex = 17;
            // 
            // lblZip
            // 
            this.lblZip.Location = new System.Drawing.Point(61, 142);
            this.lblZip.Name = "lblZip";
            this.lblZip.Size = new System.Drawing.Size(130, 22);
            this.lblZip.TabIndex = 18;
            // 
            // lblState
            // 
            this.lblState.Location = new System.Drawing.Point(61, 114);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(130, 22);
            this.lblState.TabIndex = 19;
            // 
            // txtName
            // 
            this.txtName.AutoSize = true;
            this.txtName.Location = new System.Drawing.Point(6, 24);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(47, 16);
            this.txtName.TabIndex = 20;
            this.txtName.Text = "Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 21;
            this.label1.Text = "Phone:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 16);
            this.label2.TabIndex = 22;
            this.label2.Text = "City:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 16);
            this.label3.TabIndex = 23;
            this.label3.Text = "Zip:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 16);
            this.label4.TabIndex = 24;
            this.label4.Text = "State:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lblPhone);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.lblCity);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.lblName);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.lblZip);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.lblState);
            this.groupBox4.Controls.Add(this.txtName);
            this.groupBox4.Location = new System.Drawing.Point(12, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(241, 167);
            this.groupBox4.TabIndex = 25;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Customer\'s Information";
            // 
            // lblCheese
            // 
            this.lblCheese.AutoSize = true;
            this.lblCheese.Location = new System.Drawing.Point(326, 392);
            this.lblCheese.Name = "lblCheese";
            this.lblCheese.Size = new System.Drawing.Size(109, 20);
            this.lblCheese.TabIndex = 26;
            this.lblCheese.Text = "Extra Cheese";
            this.lblCheese.UseVisualStyleBackColor = true;
            // 
            // lblMeat
            // 
            this.lblMeat.AutoSize = true;
            this.lblMeat.Location = new System.Drawing.Point(326, 418);
            this.lblMeat.Name = "lblMeat";
            this.lblMeat.Size = new System.Drawing.Size(92, 20);
            this.lblMeat.TabIndex = 27;
            this.lblMeat.Text = "Extra Meat";
            this.lblMeat.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.Location = new System.Drawing.Point(0, 0);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 30;
            // 
            // PizzaBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblMeat);
            this.Controls.Add(this.lblCheese);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "PizzaBuilder";
            this.Text = "Pizza Builder";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton lblDelivery;
        private System.Windows.Forms.RadioButton lblPickup;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton txtSmall;
        private System.Windows.Forms.RadioButton txtMedium;
        private System.Windows.Forms.RadioButton txtLarge;
        private System.Windows.Forms.RadioButton txtExtraLarge;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox lblPepperoni;
        private System.Windows.Forms.CheckBox lblSausage;
        private System.Windows.Forms.CheckBox lblBacon;
        private System.Windows.Forms.CheckBox lblHam;
        private System.Windows.Forms.CheckBox lblOnions;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox lblCity;
        private System.Windows.Forms.TextBox lblName;
        private System.Windows.Forms.TextBox lblPhone;
        private System.Windows.Forms.TextBox lblZip;
        private System.Windows.Forms.TextBox lblState;
        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox lblCheese;
        private System.Windows.Forms.CheckBox lblMeat;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}

