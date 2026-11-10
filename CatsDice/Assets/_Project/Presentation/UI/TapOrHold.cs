using System;
using UnityEngine.UIElements;

namespace CatsDice.Presentation.UI
{
    /// <summary>Tells a short press from a long one on an element: tap pledges a Treat, hold clears the Deed.</summary>
    public sealed class TapOrHold : PointerManipulator
    {
        #region Constants

        /// <summary>How long a press must last to count as a hold.</summary>
        public const long HoldMilliseconds = 450;

        #endregion

        #region Fields

        private IVisualElementScheduledItem? _holdTimer;
        private bool _held;

        #endregion

        #region Events

        /// <summary>A press released before the hold time.</summary>
        public event Action? Tapped;

        /// <summary>A press that lasted the hold time; fires once, while the finger is still down.</summary>
        public event Action? Held;

        #endregion

        #region Constructors

        /// <summary>Creates the manipulator for the primary pointer button.</summary>
        public TapOrHold()
        {
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        }

        #endregion

        #region Internal Methods

        /// <inheritdoc />
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp);
            target.RegisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
        }

        /// <inheritdoc />
        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp);
            target.UnregisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
        }

        #endregion

        #region Private Methods

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (!CanStartManipulation(evt) || !target.enabledInHierarchy)
            {
                return;
            }

            _held = false;
            target.CapturePointer(evt.pointerId);
            _holdTimer?.Pause();
            _holdTimer = target.schedule.Execute(OnHoldReached).StartingIn(HoldMilliseconds);
            evt.StopPropagation();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (!target.HasPointerCapture(evt.pointerId))
            {
                return;
            }

            target.ReleasePointer(evt.pointerId);
            _holdTimer?.Pause();
            if (!_held)
            {
                Tapped?.Invoke();
            }

            evt.StopPropagation();
        }

        private void OnCaptureOut(PointerCaptureOutEvent evt) => _holdTimer?.Pause();

        private void OnHoldReached()
        {
            _held = true;
            Held?.Invoke();
        }

        #endregion
    }
}
