// using UnityEngine;

// public class MicroscopeStageTrigger : MonoBehaviour
// {
//     public CrystallizationExperiment experiment;

//     void OnTriggerEnter(Collider other)
//     {
//         Debug.Log($"Stage trigger hit by: {other.gameObject.name} tag: {other.gameObject.tag}");
        
//         if (other.CompareTag("PetriDish"))
//             experiment.OnPlaceDish();
//     }
// }