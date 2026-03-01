import Button from "@components/button.jsx";
import css from "@features/recipe/recipe-item.module.css"
import clsx from "clsx";
import {Link} from "react-router";
import RecipeRating from "@features/recipe/recipe-rating.jsx";
import RecipeLike from "@features/recipe/recipe-like.jsx";

const RecipeItem = ({recipe}) => {
  return (
    <Link to={`/recipe/${recipe.id}`} className={css.recipe} style={{background: `url("https://picsum.photos/id/5${recipe.id}/500")`}}>
      <div className={css.header}>
        <Button className={clsx(css.button, css.title)}>{recipe.title}</Button>
        <Button className={clsx(css.button, css.author)}>{recipe.authorUsername}</Button>
      </div>
      <div className={css.footer}>
        <RecipeLike className={css.like} isLiked={recipe.isLikedByUser} id={recipe.id}/>
        <div className={css.bottom}>
          <RecipeRating id={recipe.id} rating={recipe.averageRating}/>
          <span className={css.kCal}>{Math.round(recipe.totalCalories)} kCal</span>
        </div>
      </div>
    </Link>
  )
}

export default RecipeItem
