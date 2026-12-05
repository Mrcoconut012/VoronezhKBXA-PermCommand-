using UnityEngine;

public class GuideButton : MonoBehaviour
{
    public Exhibit exhibit;
    public string introKey;

    // Кнопка вызова гида: робот идёт к экспонату, звучит вступление, открывается меню вопросов
    public void CallGuide()
    {
        if (PauseService.IsPaused || exhibit == null || GuideRobot.Instance == null) return;

        GuideRobot.Instance.GoTo(exhibit.guideStop);
        GuideRobot.Instance.Say(introKey);

        if (GuideQuestionMenu.Instance != null)
            GuideQuestionMenu.Instance.OpenFor(exhibit);
    }
}