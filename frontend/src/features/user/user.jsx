import useFetch from "@/hooks/use-fetch.js";
import {URL_RECIPE_USER, URL_USER} from "@utils/urls.js";
import css from "@features/user/user.module.css"
import buttonCSS from "@components/button.module.css"
import {useParams} from "react-router";
import {useCallback, useEffect, useRef, useState} from "react";
import Loader from "@components/loader.jsx";
import {Link} from "react-router";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import RecipeItem from "@features/recipe/recipe-item.jsx";
import UserFollow from "@features/user/user-follow.jsx";

const INITIAL_STATE_USER = {};

const INITIAL_STATE_RECIPES = [];

const User = () => {
  const doFetch = useFetch();
  const {id: parameterUserId} = useParams();
  const userId = useSelector((state) => state[AUTH_SLICE].user.id)
  const referenceIdUser = useRef(0)
  const referenceIdRecipe = useRef(0)

  const [user, setUser] = useState(INITIAL_STATE_USER);
  const [recipes, setRecipes] = useState(INITIAL_STATE_RECIPES);
  const [isLoadingUser, setIsLoadingUser] = useState(false);
  const [isLoadingRecipe, setIsLoadingRecipe] = useState(false);

  const fetchRecipes = useCallback(async (userId) => {
    if (userId === `${referenceIdRecipe.current}`) {
      return
    }
    setIsLoadingRecipe(true);
    referenceIdRecipe.current = userId;
    const response = await doFetch(`${URL_RECIPE_USER}/${userId}`);
    console.log('response', response.data)
    if (response?.success && response?.data?.recipes) {
      setRecipes(response.data.recipes)
    } else {
      setRecipes(INITIAL_STATE_RECIPES)
    }
    setIsLoadingRecipe(false)
  }, [doFetch])

  const fetchUser = useCallback(async (force = false) => {
    if (!force && parameterUserId === `${referenceIdUser.current}`) {
      return
    }
    setIsLoadingUser(true);
    referenceIdUser.current = parameterUserId;
    const response = await doFetch(`${URL_USER}/${parameterUserId}`);
    if (response?.success && response?.data?.user) {
      await fetchRecipes(parameterUserId)
      setUser(response.data.user)
    } else {
      setUser(INITIAL_STATE_USER)
    }
    setIsLoadingUser(false)
  }, [doFetch, fetchRecipes, parameterUserId])

  useEffect(() => {
    if (!parameterUserId) {
      return;
    }
    fetchUser(true);
  }, [doFetch, fetchUser, parameterUserId]);

  if (isLoadingUser || !user.id || isLoadingRecipe) {
    return <Loader/>
  }

  return (
    <div className={css.user}>
      <h1 className={css.title}>
        {user.username}
        {userId !== user.id && (
          <UserFollow id={user.id}/>
        )}
      </h1>
      <img src={`https://picsum.photos/id/2${user.id}/500`} />
      <h4>User recipes</h4>
      {`${userId}` === parameterUserId && (
        <Link
          to={`/profile`}
          className={buttonCSS.linkButton}
        >
          EDIT
        </Link>
      )}
      <div className={css.recipesContainer}>
        {recipes.map((recipe) => <RecipeItem key={recipe.id} recipe={recipe}/>)}
      </div>
    </div>
  )
}

export default User
