using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace _54
{
    //в і с
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    //математик
    public class Calculator
    {
        public double Value { get; set; } = 0;

        public void Operation(char op, double operand)
        {
            switch (op)
            {
                case '+': Value += operand; break;
                case '-': Value -= operand; break;
                case '*': Value *= operand; break;
                case '/': if (operand != 0) Value /= operand; break;
            }
        }
    }

   
    public class CalcCommand : ICommand
    {
        private char _operator;
        private double _operand;
        private double _previousValue;
        private Calculator _calculator;

        public CalcCommand(Calculator calculator, char @operator, double operand)
        {
            _calculator = calculator;
            _operator = @operator;
            _operand = operand;
        }

        public void Execute()
        {
            _previousValue = _calculator.Value; // зберігає 
            _calculator.Operation(_operator, _operand);
        }

        public void Undo()
        {
            _calculator.Value = _previousValue; // повертає
        }
    }

    public partial class Form1 : Form
    {
        private Calculator _calculator = new Calculator();
        private Stack<ICommand> _undoStack = new Stack<ICommand>(); //черга скасув
        private Stack<ICommand> _redoStack = new Stack<ICommand>();//черга поверт

        public Form1()
        {
            InitializeComponent();
            UpdateUI();
        }

        private void UpdateUI()
        {
            lblResult.Text = $"Результат: {_calculator.Value}";
            btnUndo.Enabled = _undoStack.Count > 0;
            btnRedo.Enabled = _redoStack.Count > 0;
        }

        // Спільний обробник для кнопок +, -, *, /
        private void OnOperatorClick(object sender, EventArgs e)
        {
            if (double.TryParse(txtInput.Text, out double operand))
            {
                char op = (sender as Button).Text[0];
                ICommand command = new CalcCommand(_calculator, op, operand);

                command.Execute();
                _undoStack.Push(command);
                _redoStack.Clear(); // Нова операція перериває ланцюжок Redo
                UpdateUI();
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (_undoStack.Count > 0)
            {
                ICommand command = _undoStack.Pop();
                command.Undo();
                _redoStack.Push(command);
                UpdateUI();
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (_redoStack.Count > 0)
            {
                ICommand command = _redoStack.Pop();
                command.Execute();
                _undoStack.Push(command);
                UpdateUI();
            }
        }
    }
}