<template>
  <div>
    <BrandEditor ref="editor" :brand-info="brandInfo"></BrandEditor>
    <v-row class="float-right mt-10 mr-5">
      <v-btn class="mr-4" color="success" @click="updateBrand">Update</v-btn>
      <v-btn @click="cancel">Cancel</v-btn>
    </v-row>
  </div>
</template>

<script>
import BrandEditor from "./BrandEditor";
export default {
  name: "BrandEdit",

  components: {
    BrandEditor,
  },
  data() {
    return {
      brandInfo: {
        name: "",
        quantityHistory: [],
      },
    };
  },
  mounted() {
    this.getDataFromApi();
  },
  methods: {
    getDataFromApi() {
      this.$http
        .get("/api/brands/" + this.$route.params.id)
        .then((response) => {
          this.brandInfo = response.data;
        });
    },
    cancel() {
      this.$router.push({ name: "brandsList" });
    },
    updateBrand() {
      this.$refs.editor.validate().then((success) => {
        if (!success) {
          return;
        }

        this.loading = true;
        this.$http
          .put("/api/brands/" + this.$route.params.id, this.brandInfo)
          .then(() => {
            this.$router.push({ name: "brandsList" });
          });
      });
    },
  },
};
</script>

<style scoped></style>
