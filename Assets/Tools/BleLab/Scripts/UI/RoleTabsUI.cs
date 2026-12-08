using System;
using Oeccsy.UiAutoBind;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oeccsy.BleLab
{
    /// <summary>
    /// 호스트·클라이언트 역할 탭.
    /// </summary>
    public class RoleTabsUI : MonoBehaviour
    {
        [SerializeField] [UiBind] private Button hostTabButton;
        [SerializeField] [UiBind] private Button clientTabButton;
        [SerializeField] [UiBind] private TextMeshProUGUI hostTabLabel;
        [SerializeField] [UiBind] private TextMeshProUGUI clientTabLabel;

        public event Action<LabRole> RoleSelected;

        private void Awake()
        {
            hostTabButton.onClick.AddListener(() => Select(LabRole.Host));
            clientTabButton.onClick.AddListener(() => Select(LabRole.Client));
        }

        public void Select(LabRole role)
        {
            PaintTab(hostTabButton, hostTabLabel, role == LabRole.Host);
            PaintTab(clientTabButton, clientTabLabel, role == LabRole.Client);

            RoleSelected?.Invoke(role);
        }

        private static void PaintTab(Button button, TextMeshProUGUI label, bool isSelected)
        {
            button.image.color = isSelected ? LabStyle.Ink : LabStyle.Clear;
            label.color = isSelected ? Color.white : LabStyle.Muted;
        }
    }
}
