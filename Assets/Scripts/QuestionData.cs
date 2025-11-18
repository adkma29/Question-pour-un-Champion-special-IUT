using System.Collections.Generic;

[System.Serializable]
public class Question
{
    public string id;
    public string question_theme;
    public string question_text;
    public string correct_answer;
    public string wrong_answer_1;
    public string wrong_answer_2;
    public string wrong_answer_3;
    public string explanation;
}

[System.Serializable]
public class QuestionList
{
    public List<Question> questions;
}