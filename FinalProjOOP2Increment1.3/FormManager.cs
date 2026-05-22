using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    /// <summary>
    /// Manages form navigation and prevents memory leaks
    /// </summary>
    public static class FormManager
    {
        private static Dictionary<Type, Form> _openForms = new Dictionary<Type, Form>();
        
        /// <summary>
        /// Shows a form and manages memory properly
        /// </summary>
        public static void ShowForm<T>() where T : Form, new()
        {
            Type formType = typeof(T);
            
            // Close existing form of this type if it exists
            if (_openForms.ContainsKey(formType))
            {
                _openForms[formType]?.Close();
                _openForms.Remove(formType);
            }
            
            // Create and show new form
            T form = new T();
            form.FormClosed += (s, e) => {
                _openForms.Remove(formType);
            };
            
            _openForms[formType] = form;
            form.Show();
        }
        
        /// <summary>
        /// Hides current form and shows new form
        /// </summary>
        public static void NavigateTo<T>(Form currentForm) where T : Form, new()
        {
            ShowForm<T>();
            currentForm?.Hide();
        }
        
        /// <summary>
        /// Hides current form and shows new form with parameter
        /// </summary>
        public static void NavigateTo<T>(Form currentForm, object parameter) where T : Form
        {
            Type formType = typeof(T);
            
            // Close existing form of this type if it exists
            if (_openForms.ContainsKey(formType))
            {
                _openForms[formType]?.Close();
                _openForms.Remove(formType);
            }
            
            // Create form with parameter
            T form = (T)Activator.CreateInstance(formType, parameter);
            form.FormClosed += (s, e) => {
                _openForms.Remove(formType);
            };
            
            _openForms[formType] = form;
            form.Show();
            
            currentForm?.Hide();
        }
        
        /// <summary>
        /// Closes all open forms
        /// </summary>
        public static void CloseAllForms()
        {
            foreach (var form in _openForms.Values)
            {
                form?.Close();
            }
            _openForms.Clear();
        }
        
        /// <summary>
        /// Gets the current user from GlobalData
        /// </summary>
        public static User? CurrentUser => GlobalData.CurrentUser;
        
        /// <summary>
        /// Sets the current user
        /// </summary>
        public static void SetCurrentUser(User user)
        {
            GlobalData.CurrentUser = user;
        }
    }
}
