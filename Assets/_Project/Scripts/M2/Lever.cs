using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Lever : MonoBehaviour
{
        public Transform GrabPointLevantarCalha;

        public float rotationSpeed = 5f; 

        public Transform initialPos, endPos, porticoPos;
        public TextMeshProUGUI heightLeftText, heightPorticoText;
        public float heightLeft, heightPortico;

        void Update()
        {
            if (GrabPointLevantarCalha != null)
            {
// 1. Calculate the direction to the target
                Vector3 direction = GrabPointLevantarCalha.position - transform.position;

// 2. Create the rotation we want to be in (looking at the target)
                Quaternion targetRotation = Quaternion.LookRotation(direction);

// 3. Smoothly rotate from our current rotation to the target rotation
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            heightLeft = (initialPos.position.y - endPos.position.y) / 2;
            heightLeftText.text = $"{heightLeft:F3}m";

            heightPortico = (porticoPos.position.y - endPos.position.y) / 2;
            heightPorticoText.text = $"{heightPortico:F3}m";
        }

    }

