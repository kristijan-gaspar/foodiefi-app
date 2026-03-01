import {useForm} from "@tanstack/react-form";
import FormField from "@components/form-field.jsx";
import {getErrorMinLength} from "@utils/validators.js";
import useFetch from "@/hooks/use-fetch.js";
import {URL_RECIPE, URL_RECIPE_CATEGORIES} from "@utils/urls.js";
import Button from "@components/button.jsx";
import css from "@features/recipe/recipe-update.module.css"
import {useNavigate, useParams} from "react-router";
import {useEffect, useState} from "react";
import {CircleMinus, CirclePlus} from "lucide-react";

const FIELD_NAMES = {
  title: 'title',
  instructions: 'instructions',
  categoryIds: 'categoryIds',
  ingredients: 'ingredients',
}

const FIELD_NAMES_INGREDIENT = {
  name: 'name',
  quantity: 'quantity',
  unit: 'unit',
  serving: 'serving',
  caloriesPerServing: 'caloriesPerServing',
}

const INITIAL_STATE_CATEGORIES = [];
const INITIAL_STATE_RECIPE = {};

const RecipeUpdate = () => {
  const doFetch = useFetch();
  const navigate = useNavigate();
  const {id: parameterRecipeId} = useParams();

  const [categories, setCategories] = useState(INITIAL_STATE_CATEGORIES);
  const [isLoadingCategories, setIsLoadingCategories] = useState(false);

  const [recipe, setRecipe] = useState(INITIAL_STATE_RECIPE);
  const [isLoadingRecipe, setIsLoadingRecipe] = useState(false);

  const form = useForm({
    defaultValues: {
      [FIELD_NAMES.title]: recipe.title || '',
      [FIELD_NAMES.instructions]: recipe.instructions || '',
      [FIELD_NAMES.categoryIds]: recipe.categories || [],
      [FIELD_NAMES.ingredients]: recipe.ingredients || [],
    },
    onSubmit: async ({value}) => {
      const response = await doFetch(
        `${URL_RECIPE}${parameterRecipeId ? `/${parameterRecipeId}` : ''}`,
        {
          method: parameterRecipeId ? 'PUT' : 'POST',
          values: {
            ...value,
            categoryIds: value.categoryIds.map((category) => category.id)
          }
        },
      )

      if (response.success && response.data?.recipe?.id && response.data.recipe.id !== parameterRecipeId) {
        navigate(`/recipe/${response.data?.recipe?.id}/edit`)
      }
    },
  })

  useEffect(() => {
    let ignore = false;
    const fetchCategories = async () => {
      const response = await doFetch(URL_RECIPE_CATEGORIES);
      if (!ignore && response?.success && response?.data?.categories) {
        setCategories(response.data.categories)
      }
      setIsLoadingCategories(false)
    }
    setIsLoadingCategories(true);
    setCategories(INITIAL_STATE_CATEGORIES)
    fetchCategories();

    return () => {
      ignore = true;
    }
  }, [doFetch]);

  useEffect(() => {
    if (!parameterRecipeId) {
      return;
    }
    let ignore = false;
    const fetchRecipe = async () => {
      const response = await doFetch(`${URL_RECIPE}/${parameterRecipeId}`);
      if (!ignore && response?.success && response?.data?.recipe) {
        setRecipe(response.data.recipe)
      }
      setIsLoadingRecipe(false)
    }
    setIsLoadingRecipe(true);
    setRecipe(INITIAL_STATE_RECIPE)
    fetchRecipe();

    return () => {
      ignore = true;
    }
  }, [doFetch, parameterRecipeId]);

  const deleteRecipe = async () => {
    setIsLoadingRecipe(true)
    const response = await doFetch(`${URL_RECIPE}/${parameterRecipeId}`, {method: 'DELETE'});
    if (response?.success) {
      navigate(`/`)
    }
    setIsLoadingRecipe(false)
  }

  return (
    <>
      <h1 className={css.title}>{recipe.title ? `Editing: ${recipe.title}` : 'New Recipe'}</h1>
      <form
        onSubmit={(event) => {
          event.preventDefault()
          event.stopPropagation()
          form.handleSubmit()
        }}
      >
        <form.Field
          name={FIELD_NAMES.title}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Title"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.instructions}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              type="textarea"
              label="Instructions"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.categoryIds}
          children={(field) => (
            <FormField
              label="Categories"
              type='select'
              field={field}
              options={categories}
              getOptionLabel={(option) => option.name}
              getOptionValue={(option) => option.id}
            />
          )}
        />
        <form.Field name={FIELD_NAMES.ingredients} mode="array">
          {(field) => {
            return (
              <>
                {field.state.value.map((_, index) => {
                  return (
                    <div className={css.ingredientContainer} key={index}>
                      <form.Field name={`${FIELD_NAMES.ingredients}[${index}].${FIELD_NAMES_INGREDIENT.name}`}>
                        {(subField) => {
                          return (
                            <FormField
                              label="Name"
                              field={subField}
                            />
                          )
                        }}
                      </form.Field>
                      <form.Field name={`${FIELD_NAMES.ingredients}[${index}].${FIELD_NAMES_INGREDIENT.unit}`}>
                        {(subField) => {
                          return (
                            <FormField
                              label="Unit"
                              field={subField}
                            />
                          )
                        }}
                      </form.Field>
                      <form.Field name={`${FIELD_NAMES.ingredients}[${index}].${FIELD_NAMES_INGREDIENT.quantity}`}>
                        {(subField) => {
                          return (
                            <FormField
                              label="Quantity"
                              type="number"
                              step={1}
                              min={0}
                              field={subField}
                            />
                          )
                        }}
                      </form.Field>
                      <form.Field name={`${FIELD_NAMES.ingredients}[${index}].${FIELD_NAMES_INGREDIENT.serving}`}>
                        {(subField) => {
                          return (
                            <FormField
                              label="Serving Size"
                              type="number"
                              step={1}
                              min={0}
                              field={subField}
                            />
                          )
                        }}
                      </form.Field>
                      <form.Field
                        name={`${FIELD_NAMES.ingredients}[${index}].${FIELD_NAMES_INGREDIENT.caloriesPerServing}`}>
                        {(subField) => {
                          return (
                            <FormField
                              label="Calories per Serving"
                              type="number"
                              step={1}
                              min={0}
                              field={subField}
                            />
                          )
                        }}
                      </form.Field>
                      <Button
                        onClick={() => field.removeValue(index)}
                        color="danger"
                        type="button"
                        style={{justifySelf: 'end'}}
                      >
                        <CircleMinus width='1em' height="1em"/>
                        Remove
                      </Button>
                    </div>
                  )
                })}
                <Button
                  onClick={() => field.pushValue({
                    [FIELD_NAMES_INGREDIENT.name]: '',
                    [FIELD_NAMES_INGREDIENT.quantity]: 0,
                    [FIELD_NAMES_INGREDIENT.unit]: '',
                    [FIELD_NAMES_INGREDIENT.serving]: 0,
                    [FIELD_NAMES_INGREDIENT.caloriesPerServing]: 0,
                  })}
                  type="button"
                >
                  <CirclePlus width='1em' height="1em"/>
                  Add Ingredient
                </Button>
              </>
            )
          }}
        </form.Field>
        <form.Subscribe
          selector={(state) => [state.canSubmit, state.isSubmitting]}
          children={([canSubmit, isSubmitting]) => (
            <div className={css.buttonWrapper}>
              <Button
                type="button"
                disabled={!canSubmit} loading={isSubmitting || isLoadingCategories || isLoadingRecipe}
                onClick={() => deleteRecipe()}
              >
                Delete
              </Button>
              <Button
                type="submit" disabled={!canSubmit}
                loading={isSubmitting || isLoadingCategories || isLoadingRecipe}
                color='primary'
              >
                Save
              </Button>
            </div>
          )}
        />
      </form>
    </>
  )
}

export default RecipeUpdate
