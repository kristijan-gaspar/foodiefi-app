import useFetch from "@/hooks/use-fetch.js";
import {URL_RECIPE, URL_RECIPE_ALL} from "@utils/urls.js";
import css from "@features/recipe/recipes.module.css"
import {useEffect, useState} from "react";
import Loader from "@components/loader.jsx";
import RecipeItem from "@features/recipe/recipe-item.jsx";
import {useParams, useSearchParams} from "react-router";

const INITIAL_STATE_RECIPES = [];

const Recipes = () => {
  const doFetch = useFetch();
  const {type: parameterType} = useParams();
  const [search] = useSearchParams();

  const [recipes, setRecipes] = useState(INITIAL_STATE_RECIPES);
  const [isLoadingRecipe, setIsLoadingRecipe] = useState(false);

  useEffect(() => {
    let ignore = false;
    const fetchRecipes = async () => {
      let fetchURL = URL_RECIPE_ALL;
      const UrlParameters = new URLSearchParams();

      if (['like', 'rating'].includes(search.get('sortBy'))) {
        UrlParameters.set('sortBy', search.get('sortBy'))
      }

      if (search.get('min') > 0) {
        UrlParameters.set('minCalories', search.get('min'))
      }

      if (search.get('max') > 0) {
        UrlParameters.set('maxCalories', search.get('max'))
      }

      if (search.get('category')) {
        UrlParameters.set('category', search.get('category'))
      }

      if (UrlParameters.size > 0) {
        fetchURL += `?${UrlParameters.toString()}`;
      }
      const response = await doFetch((parameterType ? `${URL_RECIPE}/${parameterType}` : fetchURL));
      if (!ignore && response?.success && response?.data?.recipes) {
        setRecipes(response.data.recipes)
      }
      setIsLoadingRecipe(false)
    }
    setIsLoadingRecipe(true);
    setRecipes(INITIAL_STATE_RECIPES)
    fetchRecipes();

    return () => {
      ignore = true;
    }
  }, [doFetch, parameterType, search]);

  if (isLoadingRecipe) {
    return <Loader/>
  }

  return (
    <div className={css.recipes}>
      {recipes.map((recipe) => <RecipeItem key={recipe.id} recipe={recipe}/>)}
    </div>
  )
}

export default Recipes
