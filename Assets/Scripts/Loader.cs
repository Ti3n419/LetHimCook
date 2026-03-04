using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader // lop static de load scene, co the goi tu moi noi ma khong can tao doi tuong
{
    public enum Scene// enum de danh dau cac scene trong game, de tranh loi goi sai ten scene
    {
        MainMenuScene,
        GameScene,
        LoadingScene
    }
    public static Scene targetScene;// bien static de luu tru scene can load, de khi load xong thi co the goi de load scene do
    public static void Load(Scene targetScene)// ham static de load scene, truyen vao scene can load
    {
        Loader.targetScene = targetScene;// gan gia tri scene can load vao bien static
        SceneManager.LoadScene(Scene.LoadingScene.ToString());// load scene loading, khi scene loading duoc load xong thi se goi ham LoaderCallBack de load scene can load
    }
    public static void LoaderCallBack()// ham static de load scene can load, ham nay se duoc goi khi scene loading duoc load xong
    {
        SceneManager.LoadScene(targetScene.ToString());// load scene can load, gia tri scene can load duoc lay tu bien static targetScene
    }
}
