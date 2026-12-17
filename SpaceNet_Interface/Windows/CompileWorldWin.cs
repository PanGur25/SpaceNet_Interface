using SpacerUnion.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SpacerUnion
{
    public partial class CompileWorldWin : Form
    {
        RadioButton[] buttons = new RadioButton[2];

        public CompileWorldWin()
        {
            InitializeComponent();
            this.KeyPreview = true;

            buttons[0] = radioButtonIndoor;
            buttons[1] = radioButtonOutdoor;
        }

        private void CompileWorldWin_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        public void UpdateLang()
        {
            this.Text = Localizator.Get("WIN_COMPWORLD_TEXT");
            buttonCompileCancel.Text = Localizator.Get("WIN_CANCEL_BUTTON");
            buttonCompileWorld.Text = Localizator.Get("WIN_COMPLIGHT_COMPILEBUTTON");
            groupBoxTypeLoc.Text = Localizator.Get("WIN_COMPWORLD_LOCTYPE");
        }

        public void OnWorldCompile()
        {
            SpaceNet.form.toolStripMenuItemMerge.Enabled = false;
            SpaceNet.form.compileLightToolStrip.Enabled = true;
            SpaceNet.form.saveZenToolStripMenuItem.Enabled = true;
            SpaceNet.form.saveUncZenToolStrip.Enabled = true;
            SpaceNet.form.toolStripMenuExtractMesh.Enabled = true;
            
            SpaceNet.form.analyseWaynetToolStripMenuItem.Enabled = true;
            SpaceNet.form.playHeroToolStrip.Enabled = true;
            SpaceNet.form.rainToolStripMenuItem.Enabled = true;
            SpaceNet.form.stripSpecialFunctions.Enabled = true;
            SpaceNet.form.cameraCoordsToolStrip.Enabled = true;
            SpaceNet.form.dayTimeToolStrip.Enabled = true;
            SpaceNet.form.toolStripMenuResetWorld.Enabled = true;
            SpaceNet.form.toolStripMenuItemMergeMesh.Enabled = false;

            SpaceNet.errorForm.ToggleInterface(true);


            SpaceNet.form.compileWorldToolStrip.Enabled = SpaceNet.form.IsWorldCanBeCompiled();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (!SpaceNet.form.IsWorldCanBeCompiled())
            {
               
               MessageBox.Show(Localizator.Get("WIN_COMPWORLD_ALREADY_COMP"));
               return;
            }


            int type = radioButtonIndoor.Checked ? 0 : 1;

            SpaceNet.form.AddText(Localizator.Get("WIN_COMPWORLD_COMPILING"));

            Stopwatch s = new Stopwatch();
            s.Start();

            SpaceNet.form.MainMenuInterfaceToggle(false);
            this.Enabled = false;

            SpaceNet.form.ResetInterface();

            Imports.Extern_CompileWorld(type);

            Utils.PrintTimeInfo("WIN_COMPWORLD_TIME", s.Elapsed.Ticks);
            // SpaceNet.form.AddText(Localizator.Get("WIN_COMPWORLD_LEVELCOMPO"));

            OnWorldCompile();

            SpaceNet.form.MainMenuInterfaceToggle(true);
            this.Enabled = true;

            this.Hide();
        }


        private void CompileWorldWin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                button1_Click(null, null);
            }

            if (e.KeyCode == Keys.Enter)
            {
                button2_Click(null, null);
            }
        }

        public void ApplySettings()
        {
            for (int i = 0; i < 2; i++)
            {
                if (buttons[i].Checked)
                {
                    Imports.Stack_PushString("worldCompileType");
                    Imports.Extern_SetSetting(i);
                    break;
                }
            }

            Imports.Stack_PushString("g1SkipLod");
            Imports.Extern_SetSetting(Convert.ToInt32(checkBoxG1NOLOD.Checked));

        }

        public void LoadSettings()
        {
            Imports.Stack_PushString("worldCompileType");
            int type = Imports.Extern_GetSetting();

            if (type >= 0 && type < buttons.Length)
            {
                buttons[type].Checked = true;
            }
        }

        private void radioButtonIndoor_CheckedChanged(object sender, EventArgs e)
        {
            ApplySettings();
        }

        private void radioButtonOutdoor_CheckedChanged(object sender, EventArgs e)
        {
            ApplySettings();
        }

        private void CompileWorldWin_Shown(object sender, EventArgs e)
        {
            checkBoxG1NOLOD.Visible = Convert.ToBoolean(Imports.Extern_IsGothic_1());

            Imports.Stack_PushString("g1SkipLod");

            checkBoxG1NOLOD.Checked = Convert.ToBoolean(Imports.Extern_GetSetting());

        }

        private void checkBoxG1NOLOD_CheckedChanged(object sender, EventArgs e)
        {
            ApplySettings();
        }
    }
}
