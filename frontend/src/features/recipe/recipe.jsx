import useFetch from "@/hooks/use-fetch.js";
import {URL_RECIPE} from "@utils/urls.js";
import css from "@features/recipe/recipe.module.css"
import buttonCSS from "@components/button.module.css"
import {useParams} from "react-router";
import {useCallback, useEffect, useRef, useState} from "react";
import RecipeRating from "@features/recipe/recipe-rating.jsx";
import Loader from "@components/loader.jsx";
import RecipeLike from "@features/recipe/recipe-like.jsx";
import {Link} from "react-router";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import UserFollow from "@features/user/user-follow.jsx";
import Comments from "@features/comments/comments.jsx";

const INITIAL_STATE_RECIPE = {
  ingredients: []
};

const Recipe = () => {
  const doFetch = useFetch();
  const {id: parameterRecipeId} = useParams();
  const userId = useSelector((state) => state[AUTH_SLICE].user.id)
  const referenceId = useRef(0)

  const [recipe, setRecipe] = useState(INITIAL_STATE_RECIPE);
  const [isLoadingRecipe, setIsLoadingRecipe] = useState(false);

  const fetchRecipe = useCallback(async (force = false) => {
    if (!force && parameterRecipeId === `${referenceId.current}`) {
      return
    }
    setIsLoadingRecipe(true);
    referenceId.current = parameterRecipeId;
    const response = await doFetch(`${URL_RECIPE}/${parameterRecipeId}`);
    if (response?.success && response?.data?.recipe) {
      setRecipe(response.data.recipe)
    } else {
      setRecipe(INITIAL_STATE_RECIPE)
    }
    setIsLoadingRecipe(false)
  }, [doFetch, parameterRecipeId])

  const handleLike = (count) => {
    setRecipe((previousState) => ({...previousState, numberOfLikes: count}));
  }

  useEffect(() => {
    if (!parameterRecipeId) {
      return;
    }
    fetchRecipe();
  }, [doFetch, fetchRecipe, parameterRecipeId]);

  if (isLoadingRecipe || !recipe.id) {
    return <Loader/>
  }

  return (
    <div className={css.recipe}>
      <h1 className={css.title}>{recipe.title}</h1>
      <img src={`https://picsum.photos/id/5${recipe.id}/500`} />
      <div className={css.infoContainer}>
        <div className={css.entry}><h4>Author</h4>
          <Link
            to={`/user/${recipe.authorId}`}
            className={buttonCSS.linkButton}
          >
            {recipe.authorUsername}
          </Link>
          {userId !== recipe.authorId && (
            <UserFollow id={recipe.authorId}/>
          )}
        </div>
        <div className={css.entry}><h4>Total Calories</h4> {recipe.totalCalories} <em>kCal</em></div>
        <div className={css.entry}>
          <h4>Likes</h4>
          {recipe.numberOfLikes}
          <RecipeLike
            isLiked={recipe.isLikedByUser}
            id={recipe.id}
            onClick={(count) => handleLike(count)}
          />
        </div>
        <div className={css.entry}><h4>Rating</h4> <RecipeRating rating={recipe.averageRating} id={recipe.id}/></div>
      </div>
      <div className={css.entry}>
        <h4>Categories</h4>

        {recipe.categories.map((category) => (
          <Link
            key={category.id}
            to={`/?category=${category.name}`}
            className={buttonCSS.linkButton}
          >
            {category.name}
          </Link>
        ))}
      </div>
      <h4>Ingredients</h4>
      <div className={css.ingredients}>
        <table>
          <thead>
          <tr>
            <th>Name</th>
            <th>Quantity</th>
            <th>Servings</th>
            <th>Calories</th>
          </tr>
          </thead>
          <tbody>
          {recipe.ingredients.map((ingredient) => {
            return (
              <tr key={`${ingredient.name}.${ingredient.quantity}.${ingredient.serving}`}>
                <td>{ingredient.name}</td>
                <td>{ingredient.quantity} <em>{ingredient.unit}</em></td>
                <td>{ingredient.serving}</td>
                <td>{ingredient.serving * ingredient.caloriesPerServing} <em>kCal</em></td>
              </tr>
            )
          })}
          </tbody>
          <tfoot>
          <tr>
            <th colSpan={3}/>
            <th>{recipe.totalCalories} <em>kCal</em></th>
          </tr>
          </tfoot>
        </table>
      </div>
      <h4>Instructions</h4>
      <p>
        {recipe.instructions}
      </p>
      {userId === recipe.authorId && (
        <Link
          to={`/recipe/${recipe.id}/edit`}
          className={buttonCSS.linkButton}
        >
          EDIT RECIPE
        </Link>
      )}
      <Comments recipe={recipe} onChange={() => fetchRecipe(true)}/>
    </div>
  )
}

export default Recipe
