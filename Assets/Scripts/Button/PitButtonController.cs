// using UnityEngine;

// public class PitButtonController : MonoBehaviour
// {
//     [Header("Button Visuals")]
//     public Renderer buttonRenderer;
//     public Material redMaterial;
//     public Material greenMaterial;

//     [Header("Animators")]
//     public Animator buttonAnimator;    // The small animation for the button moving down
//     public Animator carAnimator;       // The animator on your RaceCar
    
//     [Header("Trigger Names")]
//     public string buttonPressTrigger = "Press";
//     public string carArrivalTrigger = "StartArrival";

//     private bool isRed = false;

//     /// <summary>
//     /// This method should be called by the XR Simple Interactable 
//     /// 'Select Entered' event.
//     /// </summary>
//     // public void OnButtonPressed()
//     // {
//     //     // 1. Toggle State
//     //     isRed = !isRed;

//     //     // 2. Update Visuals and Car Logic
//     //     if (isRed)
//     //     {
//     //         if (buttonRenderer != null) buttonRenderer.material = redMaterial;
            
//     //         // Trigger the car to arrive
//     //         if (carAnimator != null)
//     //         {
//     //             carAnimator.SetTrigger(carArrivalTrigger);
//     //             Debug.Log("Button RED: Car is arriving.");
//     //         }
//     //     }
//     //     else
//     //     {
//     //         if (buttonRenderer != null) buttonRenderer.material = greenMaterial;
            
//     //         // Optional: Trigger car to leave
//     //         // carAnimator.SetTrigger("StartExit");
//     //         Debug.Log("Button GREEN: Pit stop complete.");
//     //     }

//     //     // 3. Play the physical button "click" animation
//     //     if (buttonAnimator != null)
//     //     {
//     //         buttonAnimator.SetTrigger(buttonPressTrigger);
//     //     }
//     // }




//     public void OnButtonPressed()
// {
//     // 1. Toggle the state first
//     isRed = !isRed;
//     Debug.Log("Button Clicked! State isRed: " + isRed);

//     // 2. Change the material
//     if (buttonRenderer != null)
//     {
//         buttonRenderer.material = isRed ? redMaterial : greenMaterial;
//     }
//     else
//     {
//         Debug.LogError("Button Renderer is missing on " + gameObject.name);
//     }

//     // 3. Trigger the Car
//     if (isRed)
//     {
//         if (carAnimator != null)
//         {
//             // This is the line that actually starts the animation
//             carAnimator.SetTrigger(carArrivalTrigger);
//             Debug.Log("Button RED: Car Arrival Trigger sent!");
//         }
//         else
//         {
//             // If you see this in console, you forgot to drag the car into the script!
//             Debug.LogError("Car Animator is NOT assigned in the Inspector!");
//         }
//     }

//     // 4. Button physical click animation
//     if (buttonAnimator != null)
//     {
//         buttonAnimator.SetTrigger(buttonPressTrigger);
//     }
// }
// }


















using UnityEngine;

public class PitButtonController : MonoBehaviour
{
    [Header("Dependencies")]
    public PitManager pitManager; // Link to the timer script

    [Header("Button Visuals")]
    public Renderer buttonRenderer;
    public Material redMaterial;
    public Material greenMaterial;

    [Header("Animators")]
    public Animator buttonAnimator;
    public Animator carAnimator;
    
    [Header("Trigger Names")]
    public string buttonPressTrigger = "Press";
    public string carArrivalTrigger = "StartArrival";
    public string carDepartureTrigger = "StartDeparture";

    private bool isRed = false;

    public void OnButtonPressed()
    {
        // Play physical button click animation every time it's pressed
        if (buttonAnimator != null)
        {
            buttonAnimator.SetTrigger(buttonPressTrigger);
        }

        if (!isRed)
        {
            // --- STATE 1: Button is Green. Pressing brings the car IN ---
            isRed = true;
            
            if (buttonRenderer != null) buttonRenderer.material = redMaterial;
            
            if (carAnimator != null) carAnimator.SetTrigger(carArrivalTrigger);
            
            if (pitManager != null) pitManager.StartTimer(); // Start the clock!
            
            Debug.Log("Button RED: Triggering Arrival & Starting Timer.");
        }
        else
        {
            // --- STATE 2: Button is Red. Pressing attempts to let the car OUT ---
            
            if (pitManager != null)
            {
                // Ask the manager if all tires are secure
                bool releaseSuccessful = pitManager.AttemptRelease();

                if (releaseSuccessful)
                {
                    // Success! Let the car go.
                    isRed = false;
                    if (buttonRenderer != null) buttonRenderer.material = greenMaterial;
                    if (carAnimator != null) carAnimator.SetTrigger(carDepartureTrigger);
                    
                    Debug.Log("Button GREEN: Pitstop complete. Triggering Departure.");
                }
                else
                {
                    // Fail! Tires are missing. Car stays, button stays red.
                    Debug.Log("Cannot release car yet! Finish the tires.");
                }
            }
        }
    }
}